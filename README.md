# Servicio Web de Calculadora con Cliente ASP.NET

## Descripción del proyecto
Este proyecto demuestra la implementación y el consumo de un servicio web simple en C# para realizar operaciones matemáticas básicas. La solución consta de dos proyectos separados: un primero que expone el servicio web y un cliente ASP.NET que lo consume. A diferencia de una arquitectura de capas, este proyecto se enfoca en la comunicación directa y efectiva entre el servidor y el cliente.

## Características principales
*   **Web Service (ASMX):** El proyecto del servidor es un servicio web que ofrece cuatro métodos públicos para sumar, restar, multiplicar y dividir.
*   **Cliente Web Separado:** La interfaz de usuario es una aplicación ASP.NET completamente independiente. Esto simula un entorno real donde el cliente y el servicio no están en la misma solución.
*   **Consumo Dinámico del Servicio:** El cliente se conecta al servicio web a través de su URL en tiempo de ejecución, una vez que el servicio ya está desplegado y en ejecución. Esto demuestra la habilidad de integrar componentes externos.
*   **Interfaz de Usuario Sencilla:** Un formulario web (`.aspx`) permite al usuario introducir dos números y elegir la operación, mostrando el resultado en un `Label`.
*   **Lógica en el cliente:** La lógica del cliente utiliza un objeto de la clase proxy generada (`claseSoapClient`) para invocar los métodos remotos del servicio web de forma transparente.

## Estructura del Proyecto
La solución se divide en dos proyectos principales, que fueron desarrollados de manera independiente:

### **ServicioWeb - Calculadora** (Proyecto de Servidor)
*   **Tipo:** Aplicación Web ASP.NET (con servicio web `.asmx`).
*   **Función:** Alberga los métodos para realizar las operaciones de suma, resta, multiplicación y división. Al ejecutarse, este proyecto proporciona la URL necesaria para que el cliente pueda acceder a sus métodos.

### **Cliente - Calculadora** (Proyecto de Cliente)
*   **Tipo:** Aplicación Web ASP.NET.
*   **Función:** Proporciona la interfaz gráfica de usuario para la interacción con el usuario.
*   **Interacción con el servicio:** Obtiene el resultado de las operaciones matemáticas invocando los métodos del `ServicioWebCalculadora` a través de una referencia al servicio web. Para ello, crea una instancia de la clase proxy (`claseSoapClient`) y llama a los métodos correspondientes.

## Tecnologías utilizadas
*   **C#:** Lenguaje de programación principal.
*   **ASP.NET Framework:** Plataforma de desarrollo web.
*   **Servicios Web ASMX:** Tecnología para la creación del servicio web.
*   **Formularios Web (Web Forms):** Se utilizó para la creación de la interfaz de usuario del cliente.

