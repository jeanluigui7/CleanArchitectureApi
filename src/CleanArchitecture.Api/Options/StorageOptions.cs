namespace CleanArchitecture.Api.Options
{
    public sealed class StorageOptions
    {
        /// <summary>
        /// Ruta física (absoluta o relativa) donde se guardarán las imágenes.
        /// Ejemplo: "storage/patients"
        /// </summary>
        public string PatientsPath { get; set; } = "storage/patients";

        /// <summary>
        /// Ruta pública desde la que se servirán los archivos.
        /// Ejemplo: "/files/patients"
        /// </summary>
        public string RequestPath { get; set; } = "/files/patients";
    }
}
