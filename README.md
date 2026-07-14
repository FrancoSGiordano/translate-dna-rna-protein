# Simulador del Dogma Central de la Biología 🧬

Este proyecto es un simulador bioinformático que modela los procesos moleculares del Dogma Central (Transcripción, Splicing automático aplicando la regla GU-AG y Traducción), junto con un sistema de alineamiento de secuencias por Distancia de Levenshtein para comparar los resultados teóricos obtenidos con muestras experimentales de laboratorio.

La aplicación está diseñada bajo los principios de **Clean Architecture** (separando estrictamente las capas de Dominio, Aplicación y Presentación) y está completamente contenedorizada con **Docker**, lo que permite un despliegue inmediato y sin configuraciones locales complejas.

## 🛠️ Requisitos Previos

* **Docker Desktop** instalado y en ejecución (disponible para Windows, macOS o Linux).

## 🚀 Despliegue con Docker (Paso a Paso)

Para compilar y levantar la aplicación web en un contenedor aislado, ejecutá los siguientes comandos desde tu terminal:

1.  Abre la terminal en la **raíz de la solución** (donde se encuentra el archivo `docker-compose.yml`).
2.  Construye las imágenes desde cero y levanta los servicios en segundo plano:
    ```bash
    docker-compose up --build -d
    ```
3.  Una vez finalizada la compilación y el despliegue de los contenedores, abre tu navegador web y accede a la interfaz gráfica en:
    ```text
    http://localhost:8080
    ```

### 🛑 Detener la Aplicación

Para apagar los contenedores y liberar los puertos locales de red, ejecuta en la misma terminal:
```bash
docker-compose down
