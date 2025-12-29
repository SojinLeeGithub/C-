using System;
using System.Collections.Generic;

namespace FirstProgram
{
    internal class Program
    {

        class Parent 

        {
   
            public virtual void Method()
            {
                Console.WriteLine("부모 메서드");
            }
        }

         
        class Child : Parent

        {
            public new void Method()
            {
                Console.WriteLine("자식 메서드");
            }

        }

        
        static void Main(string[] args)
        {
            Child child = new Child();
            child.Method();
            ((Parent)child).Method();

        }
    }
}


