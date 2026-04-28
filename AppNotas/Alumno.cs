using System;
using System.Collections.Generic;
using System.Text;

namespace AppNotas
{
    public class Alumno
    {
        private int id;
        private string name;
        private string lastName;
        private float nota1;
        private float nota2;
        private float nota3;
        private float notafinal;

        public Alumno(int id, string name, string lastName, float nota1, float nota2, float nota3)
        {
            this.Id = id;
            this.name = name;
            this.lastName = lastName;
            this.nota1 = nota1;
            this.nota2 = nota2;
            this.nota3 = nota3;
            this.notafinal = CalcularPromedio();
        }

        public string Name { get => name; set => name = value; }
        public string LastName { get => lastName; set => lastName = value; }
        public float Nota1 { get => nota1; set => nota1 = value; }
        public float Nota2 { get => nota2; set => nota2 = value; }
        public float Nota3 { get => nota3; set => nota3 = value; }
        public float Notafinal { get => notafinal; set => notafinal = value; }
        public int Id { get => id; set => id = value; }

        public float CalcularPromedio()
            {
            return (nota1 + nota2 + nota3) / 3;
        }
            
    }
}
