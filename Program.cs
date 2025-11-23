using ListOrder.Entities;
using ListOrder.Entities.Enums;
using System.Security.Cryptography;

namespace Exercicio_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Digite os dados do cliente:");
            Console.Write("Nome: ");
            String name = Console.ReadLine();
            Console.Write("Email: ");
            String email = Console.ReadLine();
            Console.Write("Data de nascimento (DD/MM/AAAA): ");
            DateTime birth = DateTime.Parse(Console.ReadLine());
            Client client = new Client(name, email, birth);
            Console.WriteLine("Digite a ordem do pedido: ( PendingPayment, Processing, Shipped, Delivered) ");
            OrderStatus status = Enum.Parse<OrderStatus>(Console.ReadLine());
            Order order = new Order(DateTime.Now, status, client );
            Console.WriteLine("DIgite quantos pedidos feitos: ");
            int n= int.Parse(Console.ReadLine());
            for (int i = 1; i < n; i++)
            {
                Console.WriteLine($"Digite os dados do item #{i}:");
                Console.Write("Nome do produto: ");
                String productname = Console.ReadLine();
                Console.Write("Preço do produto: ");
                double productPrice = double.Parse(Console.ReadLine());
                Console.Write("Quantidade: ");
                int quantity = int.Parse(Console.ReadLine());
                Product product = new Product(productname, productPrice);
                OrderItem orderItem = new OrderItem(quantity, productPrice, product);
                order.addItem(orderItem);

            }


            Console.WriteLine(" ");
            Console.WriteLine("Order");
            Console.WriteLine(order);


        }
    }
}