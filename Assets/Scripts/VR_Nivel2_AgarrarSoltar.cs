using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class AgarrarSoltar : MonoBehaviour
{
	[Header("Material feedback")]
	[Tooltip("Material para el objeto agarrado")]
	public Material materialAgarrado;

	[Header("Configuración de la física")]
	[Tooltip("Activa gravedad, lanzar, etc.")]
	public bool usarFisica = false;

	[Tooltip("Activado de física una vez se suelte por primera vez")]
	public bool gravedadTrasAgarre = false;

	[Tooltip("Multiplicador de velocidad al lanzar (con física activada)")]
	[Range(0.5f, 3f)]
	public float multiplicadorLanzamiento = 1.5f;

	[Header("Configuración del agarre")]
	[Tooltip("Offset desde el centro del objeto agarrado")]
	public Vector3 offsetAgarre = Vector3.zero;

	[Header("Audio (Opcional)")]
	[Tooltip("Sonido al agarrar")]
	public AudioClip sonidoAgarrar;
	[Tooltip("Sonido al soltar")]
	public AudioClip sonidoSoltar;
	[Tooltip("Sonido al imapctar")]
	public AudioClip sonidoImpacto;

	private Renderer objetoRenderer;
	private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;
	private Rigidbody rb;
	private Material materialOriginal;
	private AudioSource audioSource;
	private bool estaAgarrado = false;
	private bool gravedadActivada = false;
	private int contadorHover = 0;
	private Vector3 escalaOriginal;
	private MostrarIndicador nivel1;

	private void Start()
	{
		nivel1 = GetComponent<MostrarIndicador>();
		rb = GetComponent<Rigidbody>();
		objetoRenderer = GetComponent<Renderer>();
		grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
		escalaOriginal = transform.localScale;

		if (objetoRenderer == null)
		{
			Debug.LogError($"El objeto '{gameObject.name}' no tiene un Renderer asignado");
		}
		else
		{
			materialOriginal = objetoRenderer.material;
		}
		if (grabInteractable == null)
		{
			Debug.LogError($"El objeto '{gameObject.name}' no tiene un XRGrabInteractable asignado");
		}
		if (rb == null)
		{
			Debug.LogError($"El objeto '{gameObject.name}' no tiene un Rigidbody asignado");
		}

		ConfiguracionFisica();

		if (sonidoAgarrar != null || sonidoSoltar != null || sonidoImpacto != null)
		{
			audioSource = GetComponent<AudioSource>();

			if (audioSource == null)
			{
				audioSource = gameObject.AddComponent<AudioSource>();
			}

			audioSource.playOnAwake = false;
			audioSource.spatialBlend = 1f;
		}

		grabInteractable.hoverEntered.AddListener(OnHoverEnter);
		grabInteractable.hoverExited.AddListener(OnHoverExit);
		grabInteractable.selectEntered.AddListener(OnSelectEnter);
		grabInteractable.selectExited.AddListener(OnSelectExit);

		Debug.Log($"'{gameObject.name}' inicializado correctamente con materiales, audio y eventos de agarre");
	}

	private void OnDestroy()
	{
		if (grabInteractable != null)
		{
			grabInteractable.hoverEntered.RemoveListener(OnHoverEnter);
			grabInteractable.hoverExited.RemoveListener(OnHoverExit);
			grabInteractable.selectEntered.RemoveListener(OnSelectEnter);
			grabInteractable.selectExited.RemoveListener(OnSelectExit);
		}
	}

	void ConfiguracionFisica()
	{
		if (usarFisica)
		{
			rb.useGravity = !gravedadTrasAgarre;
			rb.interpolation = RigidbodyInterpolation.Interpolate;
			rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

			grabInteractable.movementType = UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable.MovementType.Kinematic;
			grabInteractable.throwOnDetach = true;
			grabInteractable.throwVelocityScale = multiplicadorLanzamiento;
			grabInteractable.smoothPosition = true;
			grabInteractable.smoothPositionAmount = 5f;
			grabInteractable.smoothRotation = true;
			grabInteractable.smoothRotationAmount = 5f;

			Debug.Log($"'{gameObject.name}' configurado con física");
		}
		else
		{
			rb.useGravity = false;
			rb.interpolation = RigidbodyInterpolation.None;
			rb.collisionDetectionMode = CollisionDetectionMode.Discrete;

			grabInteractable.movementType = UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable.MovementType.Instantaneous;
			grabInteractable.throwOnDetach = false;
			grabInteractable.smoothPosition = false;
			grabInteractable.smoothRotation = false;

			Debug.Log($"'{gameObject.name}' configurado sin física");
		}
	}

	void OnHoverEnter(HoverEnterEventArgs args)
	{
		contadorHover++;

		if (!estaAgarrado && contadorHover == 1)
		{
			transform.localScale = escalaOriginal * 1.1f;
		}
	}

	void OnHoverExit(HoverExitEventArgs args)
	{
		contadorHover--;

		if (contadorHover < 0)
		{
			contadorHover = 0;
		}

		if (!estaAgarrado && contadorHover == 0)
		{
			transform.localScale = escalaOriginal;
		}
	}

	void OnSelectEnter(SelectEnterEventArgs args)
	{
		estaAgarrado = true;

		if (materialAgarrado != null && objetoRenderer != null)
		{
			objetoRenderer.material = materialAgarrado;
		}

		if (sonidoAgarrar != null && audioSource != null)
		{
			audioSource.PlayOneShot(sonidoAgarrar);
		}

		Debug.Log($"'{gameObject.name}' ha sido agarrado");
	}

	void OnSelectExit(SelectExitEventArgs args)
	{
		estaAgarrado = false;

		if (materialOriginal != null && objetoRenderer != null)
		{
			if (grabInteractable.isHovered && nivel1.materialHover != null)
			{
				objetoRenderer.material = nivel1.materialHover;
			}
			else
			{
				objetoRenderer.material = materialOriginal;
			}
		}

		if (sonidoSoltar != null && audioSource != null)
		{
			audioSource.PlayOneShot(sonidoSoltar);
		}

		if (usarFisica && gravedadTrasAgarre && !gravedadActivada)
		{
			rb.useGravity = true;
			gravedadActivada = true;
			Debug.Log($"Gravedad activada para '{gameObject.name}' tras ser soltado por primera vez");
		}

		if (usarFisica && rb != null && grabInteractable.throwOnDetach)
		{
			rb.linearVelocity *= multiplicadorLanzamiento;
			rb.angularVelocity *= multiplicadorLanzamiento;

			Debug.Log($"Velocidad de lanzamiento aplicada a '{gameObject.name}' con multiplicador {multiplicadorLanzamiento}");
		}

		Debug.Log($"'{gameObject.name}' ha sido soltado");
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!usarFisica)
		{
			return;
		}

		if (collision.relativeVelocity.magnitude > 1f)
		{
			if (sonidoImpacto != null && audioSource != null)
			{
				float volumen = Mathf.Clamp01(collision.relativeVelocity.magnitude / 5f);
				audioSource.PlayOneShot(sonidoImpacto, volumen);

				Debug.Log($"'{gameObject.name}' ha impactado con '{collision.gameObject.name}' a una velocidad de {collision.relativeVelocity.magnitude}");
			}
		}
	}
}