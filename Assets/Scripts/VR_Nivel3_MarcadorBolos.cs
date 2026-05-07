using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VR_Nivel3_MarcadorBolos : MonoBehaviour
{

	[Header("UI WorldSpace")]
	public TextMeshProUGUI textoPuntuacion;
	public Button botonReset;

	[Header("Tags")]
	[Tooltip("Tag asignada a los pinos")]
	public string tagPinos = "Pino";

	[Tooltip("Tag asignado a las bolas")]
	public string tagBola = "Bola";

	[Header("Configuración")]
	[Tooltip("Ángulo minimp para considerar q un bolo esta caido")]
	public float anguloMinimoCaida = 45f;

	//VARIABLES PRIVADAS
	private GameObject[] pinos;
	private GameObject[] bolas;
	private Vector3[] posicionesIniciales;
	private Quaternion[] rotacionesIniciales;
	private Vector3[] posicionesInicialesBolas;
	private int pinosCaidos = 0;

	private GameObject[] GetBolas1()
	{
		return bolas;
	}

	private void Start()
	{


		//FindGameObjectsWithTag devuelve un array con todos los objetos que tiene el tag especificado
		//consume menos ponerlo en el Start() que en el Update() pq solo se llma una vez al inicio
		pinos = GameObject.FindGameObjectsWithTag(tagPinos);
		Debug.Log($"Encontrados {pinos.Length} pinos con tag '{tagPinos}'.");

		if (pinos.Length == 0)
		{
			{
				Debug.LogError($"No se encontraron pinos con el tag '{tagPinos}'. Asegúrate de que los pinos tengan el tag correcto asignado.");
				return;
			}

			

		}

		bolas = GameObject.FindGameObjectsWithTag(tagBola);
		Debug.Log($"Encontradas {this.bolas.Length} bolas con tag '{tagBola}'.");

		if (this.bolas.Length == 0)
		{
			Debug.LogError($"No se encontraron bolas con el tag '{tagBola}'. Asegúrate de que las bolas tengan el tag correcto asignado.");
			return;
		}

		//guardar posiciones y rotaciones iniciales de los pinos
		posicionesIniciales = new Vector3[pinos.Length];
		rotacionesIniciales = new Quaternion[pinos.Length];

		for (int i = 0; i < pinos.Length; i++)
		{
			posicionesIniciales[i] = pinos[i].transform.position;
			rotacionesIniciales[i] = pinos[i].transform.rotation;

		}

		//guardas posiciones iniciales de las bolas
		posicionesInicialesBolas = new Vector3[this.bolas.Length];
		for (int i = 0; i < this.bolas.Length; i++)
		{
			posicionesInicialesBolas[i] = this.bolas[i].transform.position;

		}

		//asignar evento al boton reset
		if (botonReset != null)
		{
			botonReset.onClick.AddListener(ResetearJuego);
			Debug.Log("Boton de reset asignado correctamente.");
		}
		else
		{
			Debug.LogError("El botón de reset no está asignado en el inspector.");
		}

		ActualizarMarcador();
	}
	private void Update()
	{
		ContarPinosCaidos();

	}

	private void ContarPinosCaidos()
	{
		int caidos = 0;

		foreach (GameObject pino in pinos)
		{
			if (EstadoCaido(pino))
			{
				caidos++;

			}

		}

		//solo actualizar marcador si ha cambiado el numero de pinos caidos
		if (caidos != pinosCaidos)
		{
			pinosCaidos = caidos;
			ActualizarMarcador();


			//STRIKE
			if (pinosCaidos == pinos.Length)
			{
				// Aquí puedes agregar la lógica que deseas ejecutar cuando todos los pinos estén caídos
				Debug.Log("¡STRIKE!Todos los pinos han caido! Juego terminadooo!!!!");
			}

		}

	}

	bool EstadoCaido(GameObject pinoAComprobar)
	{
		//calcular el angulo entre la up del pino y el vector up del mundo
		//Vector3.Angle calcula el ángulo entre dos vectores, 
		//en este caso entre el vector hacia arriba del mundo (Vector3.up) 
		//y el vector hacia arriba del pino (pino.transform.up). 
		//pino recto 0 grados, pino caido 90 grados (tumbado en el suelo)
		float angulo = Vector3.Angle(pinoAComprobar.transform.up, Vector3.up);
		return angulo > anguloMinimoCaida;
	}

	void ActualizarMarcador()
	{
		if (textoPuntuacion != null)
		{
			textoPuntuacion.text = $"Pinos Caídos: {pinosCaidos}/{pinos.Length}";
		}
		else
		{
			Debug.LogError("El texto de puntuación no está asignado en el inspector.");
		}
	}


	public void ResetearJuego()
	{
		//resetear pinos
		for (int i = 0; i < pinos.Length; i++)
		{

			GameObject pino = pinos[i];
			Rigidbody rbPino = pino.GetComponent<Rigidbody>();

			if (rbPino != null)
			{
				//eliminar velocidad para que no siga moviendose despues de resetear
				rbPino.linearVelocity = Vector3.zero;
				rbPino.angularVelocity = Vector3.zero;
			}


			//resetear posición y rotación a la inicial guardada
			pinos[i].transform.position = posicionesIniciales[i];
			pinos[i].transform.rotation = rotacionesIniciales[i];


		}
		for (int i = 0; i < bolas.Length; i++)
		{

			GameObject bola = bolas[i];
			Rigidbody rbBola = bola.GetComponent<Rigidbody>();
			if (rbBola != null)
			{
				//eliminar velocidad para que no siga moviendose despues de resetear
				rbBola.linearVelocity = Vector3.zero;
				rbBola.angularVelocity = Vector3.zero;
			}


			//resetear posición y rotación a la inicial guardada
			bolas[i].transform.position = posicionesInicialesBolas[i];

		}

		//resetear contador de pinos caidos
		pinosCaidos = 0;
		ActualizarMarcador();

		Debug.Log("Juego reseteado: pinos y bolas restaurados a sus posiciones iniciales.");



	}




}