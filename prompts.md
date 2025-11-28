**CLAUDE**

- Traduce el texto de la siguiente imagen en formato markdown (Imagen)


- Actua como un experto en Backend .NET developer, con alta experiencia en Clean Architecture.

Quiero generar un documento inicial que sera usado como guia por Cursor (AI generativa) para plater un diseño inicial para un challenge de backend developer que te adjuntare a continuacion.

Estoy pensando en usar la arquitectura Arquitectura CQRS y tambien dividir la solucion en 4 proyectos, que cubran el dominio, la infraestructura, la API y tambien el proyectos de test unitarios y de integracion (Usando XUnit).

El resultado debe ser un documento sencillo y simple en markdown, podras usar mermaid para explicar puntos importantes y tambien Diagrama de Secuencia para ver los flujos mas importantes de la API

Puedes usar como referencia basica en siguiente enlace para conceptos bases de clean arquitecture https://medium.com/@diego.coder/introducci%C3%B3n-a-las-clean-architectures-723fe9fe17fa. Tambien puedes revisar documentacion online para mejorar la propuesta inicial.
(Claude con Research y Extendep Thinking)

- Actua como un desarollador backend, con gran amor por la documentacion sencilla y clara en sus proyectos.

A partir de la informacion relacionada con una prueba tecnica para Mercado Libre, quiero que generes una documentacion sencilla a nivel tecnico de lo que es y hace la aplicacion.

Preguntas del LLM
1 Por ahora quisiera manejar un listado simple de productos, y enfocar el esfuerzo en obtener los detalles del producto, este endpoint de obtener detalles del productos podria manejar una consulta para obtener informacion basica como titulo, descripcion, precio y podemos agregar otros endpoints para cargar imagenes, y comentarios
2 Por ahora funciones avanzandas no se agregaran, el enfoque seria solo en el endpoint de obtener productos.
3 Quisiera un punto intermedio demostrar el enfoque inicial que te describi con los elementos que quiero usar en el proyecto, me tocara defender el proyecto ante otros developer asi que quiero usar los principales elementos para poder repasarlos y estudiarlos.


- Quiero reajustar el documento teniendo en cuenta lo siguiente.
1. Se va a manejar un JSON para almacenar la data de los productos. quiero que esta informacion basica este en el documento tambien. Para extraer informacion desde el sitio web real de mercado libre consulta este enlace https://articulo.mercadolibre.com.co/MCO-2836997730-apple-mac-mini-m4-16gb-ram-10cpu-256gb-ssd-2024-_JM?variation=183186452394#reco_item_pos=0&reco_backend=item_decorator&reco_backend_type=function&reco_client=home_items-decorator-legacy&reco_id=38585344-079b-4a99-b752-cb07d611408e&reco_model=&c_id=/home/second-best-navigation-trend-recommendations/element&c_uid=b6ebd464-d693-438a-9268-504e4cdcbfdb&da_id=second_best_navigation_trend&da_position=0&id_origin=/home/dynamic_access&da_sort_algorithm=ranker y tambien ten en cuenta esta estructura inicial que mire Estructura de Un Producto
    - Imagenes
    - Inventario del Produto.
    - Calificacion del Vendedor y Calificacion.
    - Productos Relacionados.
    - Productos del Vendedor.
    - Caracteristicas del Producto y Descripcion.
    - Quienes vieron este prodcuto tambien compraron.
    - Preguntas.
    - Opiniones del Producto.
2. Para efectos de simplicar el proyecto quisiera usar esta estructura, teniendo en cuenta dejar el manejo de errores y los demas puntos que ya mencionates en el documento
Meli.Products.API (.NET Soluction estructure)
    - src
        - Meli.Products.API (Project .NET 9)
        - Meli.Products.Data (Project .NET 9)
        - Meli.Products.Domain (Project .NET 9)
    - test
        - Meli.Products.API.IntegrationTests (Project .NET 9 Xunit)
        - Meli.Products.API.UnitTests (Project .NET 9 Xunit)




**CURSOR**     
- usando como base @2 initial-claud-document-v1.md quiero que se actualiza la informacion basica que se necesita en el archivo @README.md del proyecto

- Usando como base los archivos @1 test-description-v1.md y @2 initial-claud-document-v1.md crea un roadmap detallado que se va a ir trabajando en los proyectos suguiendo el plan definido en @2 initial-claud-document-v1.md 

este roadmap sera utilizado con AI Generativa para ir marcando que items ya se han agregado al proyecto, define cada paso y un checklist que se marcara como listo o actualizara una vez la AI Generativa ya lo ha agregado al proyecto.

El trabajo sera incremental asi que es IMPORTANTE la organizacion incremetal del trabajo en el proyecto, asi como tambien el ORDEN en el que se va a trabajar, ten en cuenta DOMINIO primero, luego DATA y por Ultimo la API

- Actualiza @3 road-map-by-ai.md en este POC no vamos a realizar tareas de Implementar endpoints de escritura, solo la carga de la informacion de un producto. otro detalle importante es que vamos a usar .NET 8


-Usando el roadmap @3 road-map-by-ai.md 

Comienza a trabajar en la Fase 1, aparte de esto, cada vez que termines una fase, pregúntame para que verifique y pruebe la solución.

Actualiza el documento @3 road-map-by-ai.md cada vez que termines una tarea, tambien 
verifica el Checklist de Milestones y el Estado del Roadmap

¡NO AVANCES A LA SIGUIENTE FASE SIN PREGUNTARME Y QUE PUEDA PROBARLO POR MI PARTE!



- Necesito que hagas una revision a detalle entre los archivos JSON en data y el proyecto API y tambien @Meli.Products.Domain/ y @Meli.Products.Data/ ya que la data de ejemplo para las pruebas debe cumplir a detalles con las propiedades que se definieron en el Dominio y la Data, tabmien para la parte de la @Infrastructure/ y @Features/ 

Ajusta los archivos JSON con data de prueba para cumplir los requerimientos definidos previamente

- Quiero que revises el @3 road-map-by-ai.md y verifiques la tarea de crear el archivo @run.md que sirva como guia para ejecutar la aplicacion con data la data que esta en @Development/ .
Este archivo esta actualmente vacio



**CLAUDE CODE**

- Actualiza el documento @Claude.md con la informacion de en la carpeta @ai-docs\ @docs @PROJECT-SUMMARY.md y @README.md que consideres de importancia para programar y testear el      
  proyecto
-  Quiero que verifiques el siguiente bug, estoy consultando este endpoint curl -X 'GET' \
   'https://localhost:7145/api/Products/MLB123456789/questions?pageNumber=1&pageSize=10&onlyAnswered=true' \
   -H 'accept: application/json' me esta retornando 200 OK con este body {
   "items": [],
   "totalItems": 0,
   "pageNumber": 1,
   "pageSize": 10,
   "totalPages": 0,
   "hasPreviousPage": false,
   "hasNex

(se realizo iteraciones para verificar solo los primeros endpoints)


