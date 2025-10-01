// You are developing a program to manage a call queue of customers using
// the Queue  in C#. The program creates a queue of callers and demonstrates
// the functionality of enqueueing elements into the queue and iterating over the elements and dequeuing.

using Assignment6._3;

CallQueueManager manager = new CallQueueManager();

// Enqueueing customers
manager.EnqueueCustomer(new Customer("Alice Smith", "555-1234"));
manager.EnqueueCustomer(new Customer("Bob Johnson", "555-5678"));
manager.EnqueueCustomer(new Customer("Charlie Brown", "555-9012"));

// Displaying the queue
manager.DisplayQueue();

// Peeking at the next customer
manager.PeekAtNextCustomer();

// Processing customers
manager.ProcessNextCustomer();
manager.ProcessNextCustomer();

// Peeking again
manager.PeekAtNextCustomer();

// Displaying the queue after processing
manager.DisplayQueue();

// Enqueueing another customer
manager.EnqueueCustomer(new Customer("Diana Prince", "555-3456"));

// Displaying the final queue
manager.DisplayQueue();

// Process remaining customers
manager.ProcessNextCustomer();
manager.ProcessNextCustomer(); // This will show the queue is empty
manager.ProcessNextCustomer(); // This will also show the queue is empty
