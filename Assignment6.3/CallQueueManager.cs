using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6._3
{
    internal class CallQueueManager
    {
        private Queue<Customer> callQueue = new Queue<Customer>();

        public void EnqueueCustomer(Customer customer)
        {
            callQueue.Enqueue(customer);
            Console.WriteLine($"Customer '{customer.Name}' enqueued. Queue size: {callQueue.Count}");
        }

        public void PeekAtNextCustomer()
        {
            if (callQueue.Count > 0)
            {
                Customer nextCustomer = callQueue.Peek();
                Console.WriteLine($"Next customer in queue: {nextCustomer}");
            }
            else
            {
                Console.WriteLine("Call queue is empty. No customers to peek at.");
            }
        }
        public void ProcessNextCustomer()
        {
            if (callQueue.Count > 0)
            {
                Customer nextCustomer = callQueue.Dequeue();
                Console.WriteLine($"Processing customer: {nextCustomer}. Remaining queue size: {callQueue.Count}");
            }
            else
            {
                Console.WriteLine("Call queue is empty. No customers to process.");
            }
        }

        public void DisplayQueue()
        {
            if (callQueue.Count == 0)
            {
                Console.WriteLine("Call queue is currently empty.");
                return;
            }

            Console.WriteLine("\nCurrent Call Queue:");
            int position = 1;
            foreach (Customer customer in callQueue)
            {
                Console.WriteLine($"{position}. {customer}");
                position++;
            }
            Console.WriteLine("--------------------");
        }
    }
}
