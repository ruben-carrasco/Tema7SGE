namespace _01mvc.Models.Entities
{
    public class Persona
    {
        #region atributos
        private int id;
        private string nombre;
        private string apellido;
        private int edad;
        #endregion

        #region constructores
        public Persona()
        {
        }

        public Persona(int id,string nombre, string apellido, int edad)
        {
            this.id = id;
            this.nombre = nombre;
            this.apellido = apellido;
            this.edad = edad;
        }
        #endregion

        #region getters y setters
        public int Id
        {
            get { return id; }
        }
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public string Apellido
          {
            get { return apellido; }
            set { apellido = value; }
        }
        public int Edad
        {
            get { return edad; }
            set { edad = value; }
        }
        #endregion
    }
}
