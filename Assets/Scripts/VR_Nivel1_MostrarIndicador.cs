using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class MostrarIndicador : MonoBehaviour
{
	[Header("Materiales")]
	[Tooltip("Material normal del objeto")]
	public Material materialNormal;
	[Tooltip("Material para el indicador activo")]
	public Material materialHover;

	[Header("Configuración")]
	[Tooltip("Intensidad del brillo del indicador")]
	[Range(0f, 5f)]
	public float intensidadBrillo = 1.5f;

	private Renderer objetoRenderer;
	private UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable interactable;
	private int contadorHover = 0;
	private Vector3 escalaOriginal;

	private void Start()
	{
		escalaOriginal = transform.localScale;
		objetoRenderer = GetComponent<Renderer>();
		interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable>();

		if (objetoRenderer == null)
		{
			Debug.LogError($"El objeto '{gameObject.name}' no tiene un Renderer asignado");
		}
		if (interactable == null)
		{
			Debug.LogError($"El objeto '{gameObject.name}' no tiene un XRBaseInteractable asignado");
		}

		if (materialNormal != null)
		{
			objetoRenderer.material = materialNormal;
		}

		interactable.hoverEntered.AddListener(OnHoverEnter);
		interactable.hoverExited.AddListener(OnHoverExit);
		interactable.selectExited.AddListener(OnSelectExit);

		Debug.Log($"'{gameObject.name}' inicializado correctamente con materiales y eventos de hover");
	}

	private void Update()
	{
		if (interactable.isSelected)
		{
			transform.localScale = escalaOriginal;
			return;
		}

		if (contadorHover > 0)
		{
			float pulsoEscala = 1f + Mathf.Sin(Time.time * 3f) * 0.1f;
			transform.localScale = escalaOriginal * pulsoEscala;
		}
		else
		{
			transform.localScale = escalaOriginal;
		}
	}

	private void OnDestroy()
	{
		if (interactable != null)
		{
			interactable.hoverEntered.RemoveListener(OnHoverEnter);
			interactable.hoverExited.RemoveListener(OnHoverExit);
			interactable.selectExited.RemoveListener(OnSelectExit);
		}
	}

	void OnHoverEnter(HoverEnterEventArgs args)
	{
		contadorHover++;
		Debug.Log($"Hover Enter en '{gameObject}'. Total de hovers: {contadorHover}");

		if (contadorHover == 1)
		{
			if (materialHover != null && objetoRenderer != null)
			{
				objetoRenderer.material = materialHover;
				Debug.Log($"Material cambiado a hover en '{gameObject}'");

				if (objetoRenderer != null && objetoRenderer.material.HasProperty("_EmissionColor"))
				{
					Color colorEmision = objetoRenderer.material.GetColor("_EmissionColor");
					objetoRenderer.material.SetColor("_EmissionColor", colorEmision * intensidadBrillo);
				}
			}
		}
	}

	void OnHoverExit(HoverExitEventArgs args)
	{
		contadorHover--;
		Debug.Log($"Hover Exit en '{gameObject}'. Total de hovers: {contadorHover}");

		if (contadorHover < 0)
		{
			contadorHover = 0;
		}

		if (contadorHover == 0)
		{
			if (materialNormal != null && objetoRenderer != null)
			{
				objetoRenderer.material = materialNormal;
				Debug.Log($"Material cambiado a normal en '{gameObject}'");
			}
		}
	}

	void OnSelectExit(SelectExitEventArgs args)
	{
		contadorHover = 0;

		if (contadorHover != 0 && materialNormal != null && objetoRenderer != null)
		{
			objetoRenderer.material = materialNormal;
			Debug.Log($"Material cambiado a normal en '{gameObject}'");
		}
	}
}