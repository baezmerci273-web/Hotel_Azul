using System;

namespace Hotel_Azul
{
    class program
    {
        static void Main (string[] args)
        {
            Console.WriteLine("Deposite el monto");
            double deposito= double.Parse(Console.ReadLine());
            Console.WriteLine("La Tarjeta es valida?");
            string tarjeta1 = Console.ReadLine();
            Console.WriteLine("En cuantos dias sera su llega");
            double dias=double.Parse(Console.ReadLine());
            Console.WriteLine("Es cliente VIP? (true/false)");
            bool vip= bool.Parse(Console.ReadLine());

            bool tarjeta;
            if (String.IsNullOrWhiteSpace(tarjeta1))
            {
                tarjeta = false;

            
            }
            else if (tarjeta1 == "si")
            {
                tarjeta = true;
            }
            else
            {
                tarjeta = false;
            }

            if (((deposito>0 || tarjeta) &&  dias >=2) || vip)
            {
                Console.WriteLine("Su reservacion fue confirmada"); 

            }
            else
            {
                Console.WriteLine("No podemos realizar su reserva");
            }
            Console.ReadKey();
        }   
    }
}
                     