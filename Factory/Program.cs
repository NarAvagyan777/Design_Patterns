//Task 3:
//Design a system where depending on the user input, you can create different types of Notification objects (EmailNotification, SMSNotification, PushNotification).
//Each notification type should have a method to send the notification. 

using System;

interface INotification {
    void Send(string message);
}
class EmailNotification : INotification {
    public void Send(string message) {
        Console.WriteLine($"Email send {message}");
    }
}
class SMSNotification : INotification {
    public void Send (string message) {
        Console.WriteLine($"SMS send {message}");
    }
}
class PushNotification : INotification {
    public void Send (string message) {
        Console.WriteLine($".... {message} ...");
    }
}

class Notification {
    public static  INotification Create (string type) {
        if (type == "sms") {
            return new SMSNotification ();
        }
        else if (type == "push") {
            return new PushNotification ();
        }
        else if (type == "email") {
            return new EmailNotification ();
        }
        else {
            throw new Exception ("invalid input");
        }
    }
}
class Program {
    static void Main (string[] args) {
        Console.WriteLine ("enter your variant Sms/Email/Push");
        string type = Console.ReadLine().ToLower();
        
        INotification not = Notification.Create(type);
        Console.WriteLine("input message");
        
        string message = Console.ReadLine().ToLower();
        not.Send(message);
    }
}