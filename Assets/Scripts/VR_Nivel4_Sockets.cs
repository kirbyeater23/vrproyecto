using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class SocketsVR : MonoBehaviour
{
    class TagFilter : IXRSelectFilter {
       readonly string tagPermitido;
       public TagFilter(string tag){this.tagPermitido = tag;}

        public bool canProcess => true;
        public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable){
            return interactable is MonoBehaviour mono && mono.CompareTag(tagPermitido);
		}

	}

    [Header("Configuracion socket")]
    [Tooltip("Tag que deben tener los objetos para ser aceptados por el socket")]
    public string tagObjetoPermitido = "Cubo";

    [Header("Eventos")]
    [Tooltip("Material para el estado normal del socket")]
    public Material materialVacio;

	[Tooltip("Material para el estado cuando esta cerca del objeto ")]
	public Material materialHover;

	[Tooltip("Material para el estado cuando el objeto esta colocado")]
	public Material materialColocado;


    [Header("Sonidos (Opcional)")]
    public AudioClip sonidoEncaja;
    public AudioClip sonidoRechaza;


    //private
    private XRSocketInteractor socketInteractor;
    private Renderer socketRenderer;
    private AudioSource audioSource;
    private bool objetoColocado = false;

    //Para el gestor de sockets
    public bool EstaLleno => objetoColocado;



	private void Start()
	{
		
        socketInteractor = GetComponent<XRSocketInteractor>();
        socketRenderer = GetComponent<Renderer>();

        socketRenderer.material = materialVacio;

        audioSource = gameObject.GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f; //sonido 3D


        //REGISTRAR EVENTOS DE INTERACCION
        socketInteractor.selectFilters.Add(new TagFilter(tagObjetoPermitido));

		socketInteractor.hoverEntered.AddListener(OnHoverEntered);
		socketInteractor.hoverExited.AddListener(OnHoverExited);
        socketInteractor.selectEntered.AddListener(OnSelectEntered);
        socketInteractor.selectExited.AddListener(OnSelectExited);

        Debug.Log("SocketsVR: Configurado con tag permitido: " + tagObjetoPermitido);


	}

	private void OnDestroy()
	{

        //desregistrar eventos para evitar eroores al destruir objeto
        if(socketInteractor != null){

            socketInteractor.hoverEntered.RemoveListener(OnHoverEntered);
            socketInteractor.hoverExited.RemoveListener(OnHoverExited);
            socketInteractor.selectEntered.RemoveListener(OnSelectEntered);
            socketInteractor.selectExited.RemoveListener(OnSelectExited);   
		}
		
	}

    void OnHoverEntered(HoverEnterEventArgs args){
        if(objetoColocado) return; //si ya hay un objeto, no cambiar a hover
        
        bool esPermitido = args.interactableObject is MonoBehaviour mono && mono.CompareTag(tagObjetoPermitido);

        if(esPermitido){
            socketRenderer.material = materialHover;
			//futuro texto en pantalla: "Suelta el objeto aqui"
		}


	}

	void OnHoverExited(HoverExitEventArgs args)
	{
		if (objetoColocado) return; //si ya hay un objeto, no cambiar a hover
        socketRenderer.material = materialHover;
		//futuro texto en pantall: "socket colocado"

	}

    void OnSelectEntered(SelectEnterEventArgs args)
	{
        objetoColocado = true;
        socketRenderer.material = materialColocado;
        audioSource.PlayOneShot(sonidoEncaja);

		//futuro texto en pantalla: "socket colocado"
		// futuro evento para el gestor de puertas trofeos
		//onObjetoRetirado?.Invoke();

	}

	void OnSelectExited(SelectExitEventArgs args)
	{
		objetoColocado = false;
		socketRenderer.material = materialVacio;
		audioSource.PlayOneShot(sonidoRechaza);
		//futuro texto en pantalla: "socket colocado"
		// futuro evento para el gestor de puertas trofeos
		//onObjetoRetirado?.Invoke();

	}









}