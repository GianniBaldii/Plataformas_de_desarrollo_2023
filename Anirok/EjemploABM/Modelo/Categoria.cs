using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjemploABM.Modelo
{
    public class Categoria
    {

        public int Id { get; set; }
        public String Nombre { get; set; }
        public String IsActive { get; set; }
        public bool UsaTalle { get; set; }
        public bool UsaSubcategoria { get; set; }

        public Categoria(int id, string name, string isActive)
        {
            Id = id;
            Nombre = name;
            IsActive = isActive;
            UsaTalle = false;
            UsaSubcategoria = false;

        }

        public Categoria()
        {
            UsaSubcategoria = false;
        }
    }
}
