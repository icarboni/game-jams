using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class PlayerMechanics : MonoBehaviour
{
    #region VARIABLES ###############

    [Header("Movement")]
    [Tooltip("Espacio sobre el que definiremos la entrada (input), normalmente sobre la cámara")]
    [SerializeField]
    private Transform playerInputSpace = default;
    // Máxima velocidad
    [SerializeField, Range(0f, 100f)]
    private float walkingMaxSpeed = 6f;
    [SerializeField, Range(0f, 100f)]
    private float runningMaxSpeed = 10f;
    // Máxima aceleración
    [SerializeField, Range(0f, 100f)]
    private float maxAcceleration = 10f;
    // Máxima aceleración en el aire
    [SerializeField, Range(0f, 100f)]
    private float maxAirAcceleration = 1f;
    // Variable para suavizar la rotación del player
    [SerializeField]
    private float turnSmoothTime = 0.1f;
    // Booleana para identificar si el player está corriendo o no
    [HideInInspector]
    public bool isRunning = false;
    // Variable que cambiará las animaciones cuando deban bloquear al player
    // y la usamos para que no pueda mover y no pueda cambiar el arma
    //[HideInInspector]
    public bool canMove = true;

    [Header("Jump")]
    // Altura del salto
    [SerializeField, Range(0f, 10f)]
    private float jumpHeight = 3.5f;
    // Número máximo de saltos en el aire
    [SerializeField, Range(0, 5)]
    private int maxAirJumps = 1;
    // Contador de saltos
    private int jumpPhase;
    // Buffer input, cola que registrará cada input de salto
    private Queue<string> inputsJumpQueue;
    // Tiempo en el que se borrará una entrada de la cola de salto
    [SerializeField]
    private float deleteInputJumpTime = 0.25f;

    [Header("Sloping ground and stairs")]
    // Máximo ángulo de inclinación del suelo
    [SerializeField, Range(0f, 90f)]
    private float maxGroundAngle = 35f;
    // Variable para almacenar el producto escalar mínimo según el ángulo
    private float minGroundDotProduct;
    // Máximo ángulo de inclinación de escaleras
    [SerializeField, Range(0f, 90f)]
    private float maxStairsAngle = 45f;
    // Variable para almacenar el producto escalar mínimo según el ángulo
    private float minStairsDotProduct;
    // Layers considerados como escaleras
    public LayerMask stairsLayers = -1;

    [Header("Climbing")]
    // Determina si la escalada es en modo automático o si se debe pulsar una tecla para escalar
    [SerializeField]
    private bool climbingModeAuto = false;
    // Determina en modo escalada manual si la tecla para escalar debe estar contínuamente presionada
    // o solo hace falta una vez
    [SerializeField]
    private bool climbButtonPressedContinuously = true;
    // Velocidad máxima de escalada
    [SerializeField, Range(0f, 100f)]
    private float maxClimbSpeed = 2f;
    // Aceleración máxima de escalada
    [SerializeField, Range(0f, 100f)]
    private float maxClimbAcceleration = 20f;
    // Variable para suavizar la rotación del player cuando escala
    [SerializeField]
    private float turnSmoothTimeClimbing = 2f;
    // Mámimo ángulo de escalada
    [SerializeField, Range(90, 180)]
    private float maxClimbAngle = 140f;
    // Variable para almacenar el producto escalar mínimo según el ángulo
    private float minClimbDotProduct;
    // Layers considerados como escalables
    public LayerMask climbLayers = -1;

    [Header("Snapping")]
    // Máxima velocidad permitida para pegar al suelo (100 permite pegar al suelo siempre)
    [SerializeField, Range(0f, 100f)]
    private float maxSnapSpeed = 100f;
    // Distancia máxima al suelo a la que permitiremos pegar al jugador
    [SerializeField, Min(0f)]
    float maxGroundDistanceToSnap = 1f;
    // Layers sobre las que no pegaremos al player (no consideramos como suelo)
    [SerializeField]
    private LayerMask layersToSnap = -1;

    [Header("Falling Damage")]
    // Decide si se aplica daño por caída o no
    [SerializeField]
    private bool applyFallingDamage = true;
    // Velocidad mínima de caída a partir de la cual el player recibirá daño de caída
    [SerializeField]
    private float minVelocityForFallDamage = 16f;
    // Velocidad de caída a partir de la cual el player recibirá el máximo daño de caída
    [SerializeField]
    private float maxVelocityForFallDamage = 30f;
    // Daño que recibirá el player al caer por encima d ela velocidad mínima de daño por caída
    [SerializeField]
    private float fallDamageAtMinVelocity = 10f;
    // Daño que recibirá el player al caer por encima de la velocidad máxima de daño por caída
    [SerializeField]
    private float fallDamageAtMaxVelocity = 50f;
    // Booleana para controlar si en el paso anterior el player estaba tocando el suelo
    private bool wasGrounded;
    // Variable donde almacenaremos la velocidad en Y del player antes de tocar el suelo tras caer
    private float lastFallingVelocityY = 0f;

    // -----Variables internas y de control--------
    // Variables para almacenar entradas y velocidad
    private Vector2 playerInput;
    private Vector2 mouseInput;
    private Vector3 velocity;
    // Booleana para saber si se quiere correr
    private bool running = false;
    // Variable para almacenar la velocidad con la que rota del player
    private float turnSmoothVelocity;
    // Variable para almacenar los ángulos de rotación del player en Y y en Z cuando escala
    private float turnAngleY = 0f;
    // Para almacenar si se quiere saltar
    private bool desiredJump;
    // Para almacenar el cálculo de la velocidad actual en la dirección prevista del salto
    private float alignedSpeed;
    // Contador interno de puntos de contacto con el suelo
    private int groundContactCount = 0;
    // Contador interno de puntos de contacto con paredes
    private int steepContactCount = 0;
    // Contador interno de puntos de contacto con paredes escalables
    private int climbContactCount = 0;
    // Booleana que controla si se está tocando suelo
    [HideInInspector]
    public bool OnGround => groundContactCount > 0;
    // Booleana que controla si se está tocando una pared
    private bool OnSteep => steepContactCount > 0;
    // Para almacenar cuando se quiere escalar
    private bool desiresClimbing;
    // Booleana que controla si se está escalando
    [HideInInspector]
    public bool Climbing => climbContactCount > 0 && stepsSinceLastJump > 2;
    // Variable para almacenar el vector de la normal de contacto con el suelo
    private Vector3 contactNormal;
    // Vector para almacenar la normal de contacto con paredes
    private Vector3 steepNormal;
    // Vector para almacenar la normal de contacto con paredes escalables
    private Vector3 climbNormal;
    // Vector para almacenar la última normal de contacto que fue detectada
    private Vector3 lastClimbNormal;
    // Contador para saber cuantos pasos han habido desde que se tocó suelo por última vez
    private int stepsSinceLastGrounded;
    // Contador para saber cuantos pasos han habido desde que se saltó
    private int stepsSinceLastJump;
    // Vectores para almacenar los ejes de referencia dependiendo el playerinputspace
    private Vector3 rightAxis, forwardAxis;

    [Header("Stamina")]
    // referencia a la estamina
    public Image staminaBar;
    // referencia al borde de la estamina
    public Image border;
    // estamina maxima del jugador
    [SerializeField]
    private float maxStamina = 1000;
    // stamina actual del jugador
    [SerializeField]
    private float currentStamina;
    // Booleana que indica que el player no tiene estamina
    private bool NoStamina => currentStamina == 0;

    [Header("Attacks and Weapons")]
    // Buffer input, cola que registrará cada input de ataque
    private Queue<string> inputsAttackQueue;
    // Tiempo en el que se borrará una entrada de la cola de ataque
    [SerializeField]
    private float deleteInputAttackTime = 0.25f;
    // Almacena el arma actual (0 es ninguna)
    [HideInInspector]
    public int actualWeapon = 0;
    // Indica si el arma actual puede apuntar
    [HideInInspector]
    public bool actualWeaponCanAim = false;
    [Header("Aiming")]
    // Referencia al punto de mira
    [SerializeField]
    private Transform aimPoint;
    // Aceleración cuando se apunta con un arma
    [SerializeField]
    private float aimingAcceleration = 10f;
    // Máxima velocidad si apunta con un arma
    [SerializeField]
    private float aimingMaxSpeed = 4f;
    // Sensibilidad del mouse en X
    [SerializeField]
    private float aimingXSensitivity = 2f;
    // Sensibilidad del mouse en Y
    [SerializeField]
    private float aimingYSensitivity = 1f;
    // Rotacion vertical de la camara
    [SerializeField]
    private bool invertView = false;
    // Variables donde almacenaremos el valor de las rotaciones horizontal y vertical al apuntar
    private float rotationHorizontal;
    private float rotationVertical = 0f;
    // Controla si se puede apuntar con un arma
    [HideInInspector]
    public bool CanAim => !Climbing && OnGround && canMove;
    // Controla si está apuntando con un arma
    [HideInInspector]
    public bool aiming = false;

    // Referencias a componentes
    [HideInInspector]
    public Rigidbody body;
    private PlayerHealth playerHealth;
    public SceneController sceneController;

    // Action para cuando el player interaccione con un interaccionable
    public Action Interaction;
    // Action para cuando quiera beber una poción
    public Action Drink;
    // Action para cuando inicie el ataque
    public Action<int> StartAim;
    // Action para cuando finalice el ataque
    public Action<int> EndAim;
    // Action para disparar
    public Action<int> OnShoot;
    // Action para cuando salte
    public Action Jumping;
    // Action para cuando cambie de arma
    public Action ChangeWeapon;
    // Action para indicar escala (ojo solo para helper)
    public Action<bool> IsClimbing;
    // Action para indicar que el jugador ha muerto
    public Action AnimPlayerDeath;
    public Action AnimFadeDeath;
    #endregion

    #region EVENTS ###############
    private void OnEnable() {
        playerHealth.OnDeath += PlayerDeath;
    }

    private void OnDisable() {
        playerHealth.OnDeath -= PlayerDeath;
    }

    void OnValidate()
    {
        // Usando el máximo ángulo de inclinación del suelo calculamos el producto escalar mínimo que deberá
        // tener el componente Y de la normal de contacto del player con el suelo
        minGroundDotProduct = Mathf.Cos(maxGroundAngle * Mathf.Deg2Rad);
        // y lo mismo con las escaleras
        minStairsDotProduct = Mathf.Cos(maxStairsAngle * Mathf.Deg2Rad);
        // lo mismo con la escalada
        minClimbDotProduct = Mathf.Cos(maxClimbAngle * Mathf.Deg2Rad);
    }

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        playerHealth = GetComponent<PlayerHealth>();
        currentStamina = maxStamina;
        inputsJumpQueue = new Queue<string>();
        inputsAttackQueue = new Queue<string>();
    }

    // Update is called once per frame
    void Update()
    {
        // Recoge los inputs del player
        Controls();

        // Si tenemos un espacio definido para los inputs y no estamos escalando
        if (playerInputSpace && !Climbing) {
            // Calculamos los ejes right y forward según la proyección al suelo de los correspondientes ejes del playerinputspace
            rightAxis = ProjectDirectionOnPlane(playerInputSpace.right, Vector3.up);
            forwardAxis = ProjectDirectionOnPlane(playerInputSpace.forward, Vector3.up);
        } else {
            // si no hay playerinputspace o se está escalando, entonces usamos la proyección de los vectores del worldspace correspondientes
            rightAxis = ProjectDirectionOnPlane(Vector3.right, Vector3.up);
            forwardAxis = ProjectDirectionOnPlane(Vector3.forward, Vector3.up);
        }
    }

    private void FixedUpdate()
    {
        // Actualizamos estados: velocidad actual, pasos, normales de contacto y snaptoground
        UpdateState();

        if (applyFallingDamage) {
            // Comprobamos si hay daño por caída
            CheckFallingDamage();
        }

        // Calculamos la nueva velocidad
        AdjustVelocity();

        // Si hay salto, se pone a false la booleana de control y se llama al método de salto
        //if (desiredJump) {
        //    desiredJump = false;
        //    Jump();
        //}
        // Nueva implementación de salto con cola de inputs ****************
        if (inputsJumpQueue.Count > 0) {
            if (inputsJumpQueue.Peek() == "Jump") {
                // Si hay un input de salto en el buffer input o cola de inputs, entonces llamamos al método salto
                Jump();
            }
        }

        // Implementación de ataque con cola de inputs ****************
        if (inputsAttackQueue.Count > 0) {
            if (inputsAttackQueue.Peek() == "Attack") {
                // Si hay un input en la cola de ataques, entonces llamamos al método ataque
                Attack();
            }
        }

        // Ajustamos la rotación del player
        AdjustRotationAngle();

        // Aplicamos la gravedad a la nueva velocidad
        ApplyGravity();

        // Aplicamos la nueva velocidad al rigibody
        body.velocity = velocity;

        // Gestiona la estamina y actualiza barra
        ControlStamina();

        // Reseteamos estado de contador de contactos a 0 y la normal
        ClearState();
    }

    private void OnCollisionEnter(Collision coll)
    {
        EvaluateCollision(coll);
    }

    private void OnCollisionStay(Collision coll)
    {
        EvaluateCollision(coll);
    }
    #endregion

    #region METHODS ###############

    /// <summary>
    /// Método que recoge los inputs
    /// </summary>
    private void Controls() {
        // Recogemos los inputs de movimiento de ejes X e Y, y clampeamos a magnitud 1 máximo
        if (canMove == true) {
            playerInput.x = Input.GetAxis("Horizontal");
            playerInput.y = Input.GetAxis("Vertical");
        } else {
            playerInput.x = 0;
            playerInput.y = 0;
        }
        playerInput = Vector2.ClampMagnitude(playerInput, 1f);

        // Comprobamos si está corriendo
        if (!aiming && !NoStamina) {
            running = Input.GetButton("Fire3");
        } else {
            running = false;
        }

        // Si está apuntando recogemos el movimiento del mouse para la rotación
        if (aiming) {
            mouseInput.x = Input.GetAxis("Mouse X");
            mouseInput.y = Input.GetAxis("Mouse Y");
        }

        // Recogemos input jump y lo comparamos con el valor anterior, que si era true permanecerá true
        // hasta que lo pongamos explícitamente en false (esto es para prevenir que se ponga en false
        // si no se llama a fixedupdate el siguiente frame y perdamos el salto)
        //if (canMove == true && !aiming) desiredJump |= Input.GetButtonDown("Jump");
        // Implentación del contador de input jumps ***********************************
        // Si el player puede mover y no está apuntando y hay input de salto entonces lo entramos en la cola de inputs
        if (canMove == true && !aiming && Input.GetButtonDown("Jump")) {
            inputsJumpQueue.Enqueue("Jump");
            // Y programamos un tiempo para llamar al método que borrará de la cola esta entrada
            Invoke("DeleteJumpInputFromQueue", deleteInputJumpTime);
        }

        // Definimos comportamiento de la escalada
        if (!aiming && !NoStamina && canMove) {
            if (climbingModeAuto) {
                // Modo automático siempre se escala cuando hay una pared
                desiresClimbing = true;
            } else if (climbButtonPressedContinuously) {
                // En modo manual y teniendo que pulsar el botón de escalada continuamente
                desiresClimbing = Input.GetButton("Climb");
            } else {
                // En modo manual se cambia a modo escalada al pulsar el botón de escalada una vez
                // y se sale de modo escalada al volver a pulsarlo
                desiresClimbing ^= Input.GetButtonDown("Climb");
            }
        } else {
            desiresClimbing = false;
        }

        if (Input.GetButtonDown("Interact") && !aiming) {
            Interaction?.Invoke();
        }
        if (Input.GetButtonDown("Drink") && !aiming && OnGround && canMove) {
            if (DataManager.instance.CheckInventory("Potion")) {
                Drink?.Invoke();
            }
        }
        if (Input.GetButtonDown("Weapon") && !aiming && OnGround && canMove) {
            ChangeWeapon?.Invoke();
        }
        if (Input.GetButtonDown("Aim") && OnGround && canMove) {
            if (actualWeapon != 0 && actualWeaponCanAim) {
                if (!aiming) {
                    StartAim?.Invoke(actualWeapon);
                } else {
                    EndAim?.Invoke(actualWeapon);
                }
                aiming = !aiming;
            }
        }
        if (Input.GetButtonDown("Shoot") && actualWeapon != 0) {
            // Al realizar el input de ataque y disponer de un arma, añadimos un elemento a la cola de inputs de ataque
            inputsAttackQueue.Enqueue("Attack");
            // Y programamos un tiempo para llamar al método que borrará de la cola esta entrada
            Invoke("DeleteAttackInputFromQueue", deleteInputAttackTime);
        }
    }

    /// <summary>
    /// Método para borrar el último registro del input buffer o cola de inputs de salto
    /// </summary>
    private void DeleteJumpInputFromQueue() {
        if (inputsJumpQueue.Count > 0) inputsJumpQueue.Dequeue();
    }

    /// <summary>
    /// Método para borrar el último registro del input buffer o cola de inputs de ataque
    /// </summary>
    private void DeleteAttackInputFromQueue() {
        if (inputsAttackQueue.Count > 0) inputsAttackQueue.Dequeue();
    }

    /// <summary>
    /// Actualización de estado del player (velocidad, los pasos que han habido desde que se tocaba suelo y desde que saltó,
    /// normal sobre la o las superficies de contacto...)
    /// </summary>
    private void UpdateState() {
        stepsSinceLastGrounded += 1;
        stepsSinceLastJump += 1;
        velocity = body.velocity;
        if (CheckClimbing() || OnGround || SnapToGround() || CheckSteepContacts()) {
            // Si estamos escalando o tocando suelo, o hemos pegado al player al suelo al alcanzar el final de una rampa o subir un bordillo,
            // o si se está atrapado entre paredes, o una grieta, pero pueden utilizarse los contactos con las superficies para poder salir,
            // entonces ponemos el contador de pasos desde que se tocaba suelo a 0
            stepsSinceLastGrounded = 0;
            if (stepsSinceLastJump > 1) {
                // Ponemos la fase de salto a 0 solo si han pasado más de un paso desde que se inició un salto, para evitar aterrizajes falsos
                jumpPhase = 0;
            }
            if (groundContactCount > 1) {
                // Si hay más de un contacto habremos sumado normales, así que las normalizamos
                contactNormal.Normalize();
            }
        } else {
            // Si no estamos tocando suelo reseteamos la normal a up
            contactNormal = Vector3.up;
        }
    }

    /// <summary>
    /// Chequea si una caída del player va a producirle daño al impactar con el suelo
    /// </summary>
    private void CheckFallingDamage() {
        // Si está tocando suelo y en el paso anterior no lo tocaba es que ha caído e impactado el suelo
        if (OnGround && !wasGrounded) {
            // Aplicará el daño a partir de una velocidad mínima de caída
            if (lastFallingVelocityY >= minVelocityForFallDamage) {
                // si no supera la velocidad máxima dada aplica un daño
                if (lastFallingVelocityY < maxVelocityForFallDamage) {
                    playerHealth.TakeDamage(fallDamageAtMinVelocity);
                } else {
                    // si la supera entonces aplica un daño dado mayor
                    playerHealth.TakeDamage(fallDamageAtMaxVelocity);
                }
            }
        }
    }

    /// <summary>
    /// Cálculo y ajuste de la velocidad
    /// </summary>
    private void AdjustVelocity() {
        float acceleration, speed;
        Vector3 xAxis, zAxis;
        if (Climbing) {
            // Si está escalando usaremos la velocidad y aceleración que corresponden
            acceleration = maxClimbAcceleration;
            speed = maxClimbSpeed;
            // Asignamos los ejes X y Z adecuados cuando escalamos:
            // la X del input será el eje X paralelo a la pared
            xAxis = Vector3.Cross(climbNormal, Vector3.up);
            // El eje Z será el eje Y paralelo a la pared
            zAxis = -Vector3.Cross(climbNormal, xAxis);
            // Obtenemos los vectores X y Z alineados con el suelo y normalizados
            xAxis = ProjectDirectionOnPlane(xAxis, climbNormal);
            zAxis = ProjectDirectionOnPlane(zAxis, climbNormal);
            isRunning = false;
        } else {
            // Si no escalamos:
            if (!aiming) {
                // Si no estamos apuntando con un arma, escogemos la aceleración estándar si está en el suelo
                // o la correspondiente si está en el aire
                if (OnGround) {
                    // Si está en el suelo, usaremos la aceleración máxima
                    acceleration = maxAcceleration;
                    // y para la velocidad elegimos la correspondiente si está andando o corriendo
                    speed = (running && !NoStamina) ? runningMaxSpeed : walkingMaxSpeed;
                } else if (steepContactCount == 1) {
                    // Si no está en el suelo pero está tocando una pared o pendiente con inclinación mayor que la permitida para subir
                    acceleration = 0f;
                    speed = 0f;
                } else {
                    // Si no toca suelo ni una pendiente, está en el aire y entonces usamos la aceleración permitida en el aire
                    acceleration = maxAirAcceleration;
                    // y la velocidad será la correspondiente que tuviera si corría o no
                    speed = (running && !NoStamina) ? runningMaxSpeed : walkingMaxSpeed;
                }
                isRunning = OnGround && running && !NoStamina;
            } else {
                // Si estamos apuntando, elegimos la aceleración y velocidad correspondientes
                acceleration = aimingAcceleration;
                speed = aimingMaxSpeed;
                isRunning = false;
            }
            // los ejes son los calculados en el update
            xAxis = rightAxis;
            zAxis = forwardAxis;
            // Y obtenemos los vectores X y Z alineados con el suelo y normalizados
            xAxis = ProjectDirectionOnPlane(xAxis, contactNormal);
            zAxis = ProjectDirectionOnPlane(zAxis, contactNormal);
        }

        // Calculamos la proyección de la velocidad en cada uno de estos ejes,
        // para obtener la velocidades X y Z relativas
        // float currentX = Vector3.Dot(velocity, xAxis);
        // float currentZ = Vector3.Dot(velocity, zAxis);
        // =========== ACTUALIZACION
        // Cambiamos la forma de ajustar la velocidad, ya que al aplicar la aceleración sin tener en cuenta la velocidad actual,
        // lo que se producía si no se tenía suficiente acelración para parar instantáneamente era que la velocidad se alineaba
        // con el eje más cercano, ya que deceleraba a la misma velocidad en ambos ejes por lo que el más pequeño llegaba primero
        // a cero. De la misma manera se producía un zigzag agudo al mover a la izquierda o a la derecha alineado con la cámara.

        // Por tanto ahora vamos a usar un vector de ajuste de velocidad en vez de los componentes en cada eje independientes:
        Vector3 adjustedVelocity;
        adjustedVelocity.x = playerInput.x * speed - Vector3.Dot(velocity, xAxis);
        adjustedVelocity.z = playerInput.y * speed - Vector3.Dot(velocity, zAxis);
        adjustedVelocity.y = 0f;

        /*
        // Calculamos el máximo cambio de la velocidad teniendo en cuenta la máxima aceleración posible ya determinada
        float maxSpeedChange = acceleration * Time.deltaTime;
        // Calculamos la nueva velocidad acercando la actual a la deseada según el máximo cambio posible
        // de la misma calculado antes
        float newX = Mathf.MoveTowards(currentX, playerInput.x * speed, maxSpeedChange);
        float newZ = Mathf.MoveTowards(currentZ, playerInput.y * speed, maxSpeedChange);
        // Ajustamos la velocidad añadiendo las diferencias entre las nuevas y las anteriores velocidades
        // a lo largo de los ejes relativos
        velocity += xAxis * (newX - currentX) + zAxis * (newZ - currentZ);
        */

        // Así ahora clampeamos el vector de ajuste al máximo cambio de velocidad permitido:
        adjustedVelocity = Vector3.ClampMagnitude(adjustedVelocity, acceleration * Time.deltaTime);
        // Y ajustamos la velocidad en cada eje pero con los cambios calculados de forma interdependiente
        velocity += xAxis * adjustedVelocity.x + zAxis * adjustedVelocity.z;

    }

    /// <summary>
    /// Aplica la gravedad al cálculo de la nueva velocidad
    /// </summary>
    private void ApplyGravity() {
        if (Climbing) {
            // Si está escalando, no aplicamos la gravedad, pero aplicamos la misma aceleración de escalada
            // en la dirección contraria a la normal de contacto, reducida un 10% para no quedar atascado en las
            // esquinas interiores de 90º. De esta forma conseguimos "agarrar" a la pared al player cuando escala
            velocity -= climbNormal * (maxClimbAcceleration * 0.9f * Time.deltaTime);
        } else if (OnGround && velocity.sqrMagnitude < 0.01f) {
            // Si estamos en el suelo y estamos prácticamente parados sin movernos, para evitar desplazarnos por la gravedad
            // debido a la pendiente, vamos entonces a contrarestarla para "pegarlo" al suelo. Esto lo hacemos sumando a la
            // velocidad la proyección de la gravedad sobre la normal de contacto
            velocity += contactNormal * (Vector3.Dot(Physics.gravity, contactNormal) * Time.deltaTime);
        } else if (desiresClimbing && OnGround) {
            // Para evitar que el player salga despedido tras alcanzar la parte superior de una pared, aplicamos
            // la aceleración de "agarre" junto a la gravedad cuando no estamos escalando pero queremos (presionando
            // el botón climb) y estamos en el suelo
            velocity += (Physics.gravity - contactNormal * (maxClimbAcceleration * 0.9f)) * Time.deltaTime;
        } else {
            // Solo aplicamos la gravedad si no está escalando, ni queriendo escalar tocando aún el suelo
            velocity += Physics.gravity * Time.deltaTime;
        }
    }

    /// <summary>
    /// Calcula el ángulo de rotación del player según su movimiento
    /// </summary>
    private void AdjustRotationAngle() {
        if (!Climbing) {
            if (aiming) {
                // Calculamos la rotación según el mouse y la sensibilidad
                rotationHorizontal = mouseInput.x * aimingXSensitivity;
                rotationVertical = mouseInput.y * aimingYSensitivity * (invertView ? 1 : -1);

                // Realizamos las rotaciones del punto de mira
                var angles = aimPoint.localEulerAngles;
                angles.x += rotationVertical;
                angles.y += rotationHorizontal;
                angles.z = 0;

                // Limitamos los ángulos de rotación
                var angle = angles.x;
                if (angle > 20 && angle < 180) {
                    angles.x = 20;
                } else if (angle < 340 && angle >= 180) {
                    angles.x = 340;
                }

                aimPoint.localEulerAngles = angles;

                /*
                // Si nos movemos cuando apuntamos podemos rotar
                if (playerInput.x == 0 && playerInput.y == 0) {
                    // Rotamos al jugador en Y según el punto de mira
                    transform.rotation = Quaternion.Euler(0, aimPoint.eulerAngles.y, 0);
                    // Reseteamos el punto de mira solo al ángulo en X
                    aimPoint.localEulerAngles = new Vector3(angles.x, 0f, 0f);
                }
                */
                // Dejamos rotar apuntando aunque nos estemos moviendo
                transform.rotation = Quaternion.Euler(0, aimPoint.eulerAngles.y, 0);
                aimPoint.localEulerAngles = new Vector3(angles.x, 0f, 0f);

            } else if (velocity.magnitude >= 0.05f && (Mathf.Abs(velocity.x) > 0.01f || Mathf.Abs(velocity.z) > 0.01f)) {
                // Calculamos cuánto debe rotar el player en el eje Y según velocity. Para ello calculamos el arcotangente, el cual
                // nos da el ángulo formado entre el eje X y el vector XZ (https://es.wikipedia.org/wiki/Arcotangente_de_dos_par%C3%A1metros)
                // y lo pasamos de radianes a grados.
                float targetAngle = Mathf.Atan2(velocity.x, velocity.z) * Mathf.Rad2Deg;
                // Calculamos el ángulo a rotar suavizando el movimiento de rotación
                turnAngleY = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
                // Rotamos el player
                transform.rotation = Quaternion.Euler(0, turnAngleY, 0);
            }
        } else {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(-climbNormal), turnSmoothTimeClimbing * Time.deltaTime);
        }
    }

    /// <summary>
    /// Método que controla y ejecuta los saltos
    /// </summary>
    private void Jump() {
        // Variable para seleccionar la dirección de salto según la situación del player
        Vector3 jumpDirection;
        if (OnGround) {
            // Cuando esté en el suelo escogemos la normal de contacto con el suelo
            jumpDirection = contactNormal;
        } else if (OnSteep) {
            // Si está tocando una o más paredes escogemos la normal de contacto con la misma o la media si son más de una
            jumpDirection = steepNormal;
            // Reseteamos la fase de salto a 0 para permitir que sea posible saltar de pared a una nueva secuencia de saltos aéreos
            jumpPhase = 0;
        } else if (maxAirJumps > 0 && jumpPhase <= maxAirJumps) {
            // Si no está en el suelo ni tocando paredes, entonces está en el aire y puede hacer salto en el aire siempre que
            // el número de saltos en el aire sea mayor que cero y la fase de salto sea menor o igual que el número máximo de
            // saltos en el aire, si es así escogemos la normal de contacto que se habrá igualado al vector up.
            // Y nos saltamos la fase 0 si ha hecho salto en el aire, ya que sino se permitiría saltar en el aire una vez más
            // después de caer de una superficie sin saltar.
            if (jumpPhase == 0) {
                jumpPhase = 1;
            }
            jumpDirection = contactNormal;
        } else {
            // Si no en ninguno de los casos anteriores, entonces no se puede saltar
            return;
        }
        // Para el nuevo buffer input, si se ejecuta el salto borramos la última entrada de la cola
        inputsJumpQueue.Dequeue();

        // Reseteamos contador de pasos desde que se saltó
        stepsSinceLastJump = 0;
        // Incrementamos contador de fase de salto
        jumpPhase += 1;
        // Calculamos la velocidad de salto con la fórmula física que usa la altura de salto máxima
        float jumpSpeed = Mathf.Sqrt(-2f * Physics.gravity.y * jumpHeight);
        // Sumamos el vector ascendente a la dirección de salto y normalizamos. La dirección final es la media de ambos.
        // Esto no afecta el salto desde una superficie plana o en el aire, en cambio en una pared vertical se convierte
        // en un salto de 45º, permitiendo ascender usando saltos de pared a pared, por ejemplo para alcanzar una altura.
        // Los saltos desde superficies semiinclinadas se verán algo afectados, que es lo más normal al saltar mientras
        // se sube una pendiente.
        jumpDirection = (jumpDirection + Vector3.up).normalized;
        // Calculamos la proyección de la velocidad en la dirección de salto usando el producto escalar, ya que queremos
        // alinear el salto con la dirección de salto determinada
        alignedSpeed = Vector3.Dot(velocity, jumpDirection);
        // Para evitar que con múltiples saltos nunca superemos la velocidad necesaria para alcanzar la altura deseada con un salto:
        // Si ya tenemos velocidad en la dirección del salto, la restaremos a la velocidad de salto calculada, ya que no queremos superarla,
        // y si la existente es superior entonces la calculada la dejamos a cero para no aumentar la existente al sumarla.
        if (alignedSpeed > 0f) {
            jumpSpeed = Mathf.Max(jumpSpeed - alignedSpeed, 0f);
        }

        /* TODO else if (OnSteep) {
        // Revisar para hacer que el salto entre paredes llegue más alto (como si fuese un salto normal desde el suelo)
        jumpSpeed = jumpSpeed + alignedSpeed;
        }*/

        // Variamos la velocidad según la velocidad de salto teniendo en cuenta la normal de contacto con el suelo
        velocity += jumpDirection * jumpSpeed;

        Jumping?.Invoke();
    }

    /// <summary>
    /// Método que controla y ejecuta los ataques
    /// </summary>
    private void Attack() {
        if (OnGround && !Climbing) {
            inputsAttackQueue.Dequeue();
            OnShoot?.Invoke(actualWeapon);
        }
    }

    /// <summary>
    /// Método que evalúa las colisiones, ya sean con suelo, con paredes, o con superficies escalables
    /// </summary>
    /// <param name="collision"></param>
    private void EvaluateCollision(Collision collision) {
        // Almacenamos el layer de la colisión
        int layer = collision.gameObject.layer;
        // Escogemos el producto escalar calculado según el layer de la colisión, sea ground o stairs
        float minDot = GetMinDot(layer);
        // Recorremos todas las colisiones
        for (int i = 0; i < collision.contactCount; i++) {
            // Calculamos el vector normal en el punto de contacto
            Vector3 normal = collision.GetContact(i).normal;

            // Si la componente Y de la normal es mayor o igual que el mínimo producto escalar calculado según el ángulo de inclinación
            if (normal.y >= minDot) {
                // es que estamos tocando suelo
                groundContactCount += 1;
                // Sumamos las normales de contacto para que en el caso de que hayan varios contactos con distintos planos tener
                // una normal que represente un plano de suelo que sea la media de todos. De esta forma el salto será más realista
                contactNormal += normal;
            } else {
                // Si llegamos aquí es que no es un contacto con el suelo, es una ladera con inclinación superior a la que se puede subir
                // o es una pared, escalable o no
                if (normal.y > -0.01f) {
                    // verificamos si hay contacto con pared, para ello comprobamos si la componente Y
                    // de la normal de contacto es cero, o para dar margen, es mayor que -0.01
                    // y entonces aumentamos el contador de contactos con paredes y sumamos las normales de contacto con paredes
                    steepContactCount += 1;
                    steepNormal += normal;
                }
                if (desiresClimbing &&
                    !NoStamina &&
                    normal.y >= minClimbDotProduct &&
                   (climbLayers & (1 << layer)) != 0) {
                    // verificamos, si se desea escalar, si es una pared escalable, para ello comprobamos si la componente Y de la normal de
                    // contacto es mayor o igual que el producto escalar mínimo de escalada (calculado según el ágnulo de inclinación de
                    // pared escalable), y también si el layer de la colisión está en los layers escalables, si se cumplen ambas condiciones
                    // entonces aumentamos el contador de escalada y sumamos la normal correspondiente
                    climbContactCount += 1;
                    climbNormal += normal;
                    // Guardamos la normal del último contacto, para usarla en checkclimbing
                    lastClimbNormal = normal;
                }
            }
        }
    }

    /// <summary>
    /// Reseteo del contador de contactos y la normal de contacto
    /// </summary>
    private void ClearState() {
        // Actualizo antes de avanzar un paso si el player está tocando el suelo
        wasGrounded = OnGround;
        // Guardo la velocidad que tiene antes de avanzar al paso siguiente
        lastFallingVelocityY = Mathf.Abs(velocity.y);
        // Reseteamos contador de los puntos de contacto
        groundContactCount = 0;
        steepContactCount = 0;
        climbContactCount = 0;
        // Reseteamos las normales de contacto a 0
        contactNormal = Vector3.zero;
        steepNormal = Vector3.zero;
        climbNormal = Vector3.zero;
    }

    /// <summary>
    /// Calcular la proyección de un vector de dirección en una superficie usando su normal de contacto con la misma
    /// </summary>
    /// <param name="direction"></param>
    /// <param name="normal"></param>
    /// <returns></returns>
    private Vector3 ProjectDirectionOnPlane(Vector3 direction, Vector3 normal) {
        return (direction - normal * Vector3.Dot(direction, normal)).normalized;
    }

    /// <summary>
    /// Método para evitar que cuando se alcanza el final de una rampa, o se topa con un escalón,
    /// el player salga despedido debido al impulso ascendente, así buscaremos pegar al suelo al player
    /// </summary>
    /// <returns></returns>
    private bool SnapToGround() {
        // Solo intentaremos pegar al suelo una sola vez inmediatamente después de perder contacto con el suelo,
        // para ello tenemos el contador de pasos que han habido desde que se tocó suelo por última vez, y no
        // tampoco pegar al suelo si se ha saltado para lo que chequearemos el contador de pasos desde que se saltó
        if (stepsSinceLastGrounded > 1 || stepsSinceLastJump <= 2) {
            // abortamos si ya no es el primer paso desde que se tocó suelo por última vez o si solo hace dos o menos
            // pasos desde que se saltó
            return false;
        }
        // Nos guardamos la magnitud de la velocidad actual
        float speed = velocity.magnitude;
        // Si la velocidad es mayor que la máxima permitida para pegar al suelo abortamos
        if (speed > maxSnapSpeed) {
            return false;
        }
        // Lanzamos raycast hacia abajo desde el player y si no hay nada a lo que podamos snapear entonces abortamos
        if (!Physics.Raycast(body.position, Vector3.down, out RaycastHit hit, maxGroundDistanceToSnap, layersToSnap)) {
            return false;
        }
        // Si la componente Y de la normal que nos devuelve el raycast es menor que la mínima calculada necesaria para
        // considerar que está tocando suelo (o las escaleras) entonces abortamos
        if (hit.normal.y < GetMinDot(hit.collider.gameObject.layer)) {
            return false;
        }
        // Llegados aquí consideramos que acabamos de perder contacto con el suelo pero aún estamos sobre el mismo,
        // por lo que pegaremos al jugador al suelo.
        // Así que volvemos a poner el contador de contactos con el suelo a 1
        groundContactCount = 1;
        // Y utilizaremos la normal con el suelo encontrada con el raycast como la normal de contacto
        contactNormal = hit.normal;
        // Alinearemos la velocidad actual con el suelo,
        // calculamos el producto escalar de la velocidad con la normal del suelo para obtener la proyección de la velocidad sobre la normal
        float dot = Vector3.Dot(velocity, hit.normal);
        if (dot > 0) {
            // si es positivo, es decir que la velocidad no esté ya apuntado hacia el suelo (por ejemplo porque la gravedad ya la haya modificado)
            // restamos el vector velocidad del vector normal multiplicado con la magnitud de la proyección para obtener el nuevo vector alineado con el suelo
            // y una vez normalizado lo multiplicamos por la magnitud de la velocidad que llevábamos, obteniendo la nueva velocidad alineada
            velocity = (velocity - hit.normal * dot).normalized * speed;
            // aunque con esto el player aún estaría en el aire, la dirección de la nueva velocidad y la gravedad harán que vuelva al suelo
        }
        // y finalmente salimos con true para indicar que hemos pegado al suelo de nuevo al jugador
        return true;
    }

    /// <summary>
    /// Método que si el player está escalando iguala la normal de contacto a la normal de contacto de escalada y pone a 1 el contador de contactos de suelo,
    /// además sirve para controlar si el player está en una grieta atrapado entre pendientes sin poder escalar, en este caso comprobamos
    /// </summary>
    /// <returns></returns>
    private bool CheckClimbing() {

        IsClimbing?.Invoke(Climbing);

        // Si está escalando
        if (Climbing) {
            // Si hay contacto con más de una pared escalable
            if (climbContactCount > 1) {
                // normalizamos la normal calculada (suma de todas las normales de contacto)
                climbNormal.Normalize();
                // Proyectamos la normal de escalada calculada y normalizada sobre el vector up para obtener el componente Y
                float upDot = Vector3.Dot(Vector3.up, climbNormal);
                // Si la componente Y de la normal es mayor o igual que mínimo producto escalar calculado para considerar que está tocando suelo,
                // entonces es que estamos en una grieta
                if (upDot >= minGroundDotProduct) {
                    // Usaremos la última normal de contacto de escalada en vez de la media de todas
                    climbNormal = lastClimbNormal;
                }
            }
            groundContactCount = 1;
            contactNormal = climbNormal;
            return true;
        }
        return false;
    }

    /// <summary>
    /// Devuelve el mínimo producto escalar según el layer sea el suelo o las escaleras
    /// </summary>
    /// <param name="layer"></param>
    /// <returns></returns>
    private float GetMinDot(int layer) {
        // Si el layer está en las layers de escaleras, devuelve el producto escalar mínimo de escaleras, si no entonces devuelve el del suelo
        return (stairsLayers & (1 << layer)) == 0 ? minGroundDotProduct : minStairsDotProduct;
    }

    /// <summary>
    /// Método que chequea si estamos en contacto con varias paredes y si se pueden utilizar estos contactos para simular que se toca el suelo,
    /// esto puede ser necesario por ejemplo si el player queda atrapado en una grieta, en contacto con dos o más superficies inclinadas y sin tocar suelo
    /// </summary>
    /// <returns></returns>
    private bool CheckSteepContacts() {
        // Si hay contacto con más de una superficie inclinada
        if (steepContactCount > 1) {
            // normalizamos la normal calculada (suma de todas las normales de contacto)
            steepNormal.Normalize();
            // Si la componente Y de la normal es mayor o igual que mínimo producto escalar calculado para considerar que está tocando suelo
            if (steepNormal.y >= minGroundDotProduct) {
                // Vamos a "simular" que toca el suelo utilizando la normal calculada y devolvemos true con la función
                groundContactCount = 1;
                contactNormal = steepNormal;
                return true;
            }
        }
        // Si no hay más de un contacto con paredes, no estamos en una grieta o atrapado entre paredes, por tanto la función devuelve false
        return false;
    }

    /// <summary>
    /// Método que disminuirá la estamina y actualizará la barra
    /// </summary>
    public void ChangeStamina(int amount) {
        // aplicamos el descenso
        currentStamina = Mathf.Clamp(currentStamina + amount, 0f, maxStamina);
        // actualizamos el estado de la barra de stamina
        staminaBar.fillAmount = currentStamina / maxStamina;
    }

    /// <summary>
    /// Gestiona la estamina
    /// </summary>
    public void ControlStamina() {
        if ((isRunning && Mathf.Abs(velocity.magnitude) > walkingMaxSpeed) || (Climbing && Mathf.Abs(velocity.magnitude) > 0)) {
            // Reducimos la estamina al correr o escalar
            ChangeStamina(-1);
            // Si el alpha de la estamina es menor la aumenta cuando se mueva el player
            if (staminaBar.color.a < 1f) {
                staminaBar.color = new Vector4(1f, 1f, 1f, staminaBar.color.a + 0.1f);
                border.color = new Vector4(1f, 1f, 1f, border.color.a + 0.1f);
            }
        } else {
            // En caso de que no esté consumiendo stamina, está en el suelo y no escala, aumentaremos la estamina
            if (currentStamina < maxStamina && OnGround && !Climbing) {
                if (Mathf.Abs(velocity.magnitude) < 1f) {
                    // Si está parado
                    ChangeStamina(+2);
                } else {
                    // Si está andando
                    ChangeStamina(+1);
                }
            }
            // Si la stamina está llena, disminuiremos lentamente el alfa de la stamina
            if (currentStamina == maxStamina) {
                if (staminaBar.color.a > 0f) {
                    staminaBar.color = new Vector4(1f, 1f, 1f, staminaBar.color.a - 0.01f);
                    border.color = new Vector4(1f, 1f, 1f, border.color.a - 0.01f);
                }
            }
        }
    }

    //
    [ContextMenu("TestStamina")]
    public void TestStamina() {
        ChangeStamina(-1);
    }

    /// <summary>
    ///  Método para cambiar el modo de escalada
    /// </summary>
    public void ChangeClimbingMode() {
        climbingModeAuto = !climbingModeAuto;
    }

    /// <summary>
    /// Método que cambia en el modo manual de escalada entre:
    /// - modo pulsando contínuamente la tecla de escalar
    /// - modo pulsando una sola vez para escalar y otra para dejar de escalar
    /// </summary>
    public void ChangeClimbButtonMode() {
        climbButtonPressedContinuously = !climbButtonPressedContinuously;
    }

    /// <summary>
    /// Muerte del player
    /// </summary>
    void PlayerDeath() {
        canMove = false;
        AnimPlayerDeath?.Invoke();
        AnimFadeDeath?.Invoke();
        Invoke("WakeUp", 4f);
    }

    void WakeUp() {
        sceneController.ChangeScene("Room");
    }
    #endregion
}