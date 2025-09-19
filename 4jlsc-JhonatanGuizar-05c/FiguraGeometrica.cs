using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4jlsc_JhonatanGuizar_05c
{
    namespace _4JLSC_JhonatanGuizar_04cs
    {
        //se define clase abtracta que se define clase Cuadrilatero Triangulo Circulo
        abstract class Figurageometrica
        {
            public abstract string Descripcion();
            public abstract double Area();


        }
        //Clase como Cuadrilatero son clases hijas de la clase Figurageometrica
        class Cuadrilatero : Figurageometrica
        {
            private double baseCuadrilatero;
            private double altura;
            public Cuadrilatero(double baseCuadrilatero, double altura)
            {
                this.baseCuadrilatero = baseCuadrilatero;
                this.altura = altura;
            }
            public override string Descripcion()
            {
                //if condicional de comparacion de altura con base para declarar si es cuadrado o rectangulo
                return "figura geometrica Cuadrilatero";
            }
            public override double Area()
            {
                return baseCuadrilatero * altura;
            }
        }
        class Triangulo : Figurageometrica

        {
            private double baseTriangulo;
            private double altura;
            public Triangulo(double baseTriangulo, double altura)
            {
                this.baseTriangulo = baseTriangulo;
                this.altura = altura;
            }
            public override string Descripcion()
            {
                return "figura geometrica Triangulo";
            }
            public override double Area()
            {
                return ((baseTriangulo * altura) / 2);
            }
        }

        class Circulo : Figurageometrica
        {
            private double radio;
            public Circulo(double radio)
            {
                this.radio = radio;

            }

            public override string Descripcion()
            {
                return "figura geometrica Circulo";
            }
            //Override es el que ralaciona con la clase abstracta(Principal) 
            public override double Area()
            {
                return (radio * radio) * Math.PI;
            }
        }
    }
}
