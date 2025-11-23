using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ListOrder.Entities.Enums;

namespace ListOrder.Entities
{
    internal class Order
    {
        public DateTime Moment { get; set; }
        public OrderStatus Status { get; set; }

        public Client Client { get; set; }

        public List<OrderItem> item { get; set; } = new List<OrderItem>();


        public Order()
        {
        }

        public Order(DateTime moment, OrderStatus status, Client client)
        {
            Moment = moment;
            Status = status;
            Client = client;
        }

        public void addItem(OrderItem items)
        {
            item.Add(items);
        }

        public void removeItem(OrderItem items)
        {
            item.Remove(items);
        }

        public double Total()
        {
            double sum = 0.0;
            foreach (OrderItem items in item)
            {
                sum += items.SubTotal();
            }
            return sum;
        }
        override public string ToString() {
            StringBuilder sb = new StringBuilder();
        


            sb.AppendLine("Order moment: " + Moment);
            sb.AppendLine("Order status: " + Status);
            sb.AppendLine("Client: " + Client.Name + " (" + Client.Birth.ToString("dd/MM/yyyy") + ") - " + Client.Email);
            sb.AppendLine("Order items:");
            foreach (OrderItem items in item)
            {
                sb.AppendLine(items.ToString());
            }
            sb.AppendLine("Total price: $" + Total().ToString("F2"));
            return sb.ToString();
        }
    }
}
