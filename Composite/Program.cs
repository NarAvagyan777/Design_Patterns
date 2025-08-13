using System;
 
    public interface ITaskItem {
        string GetName();
        void Display (string indent);
    }
    class SimpleTask : ITaskItem {
        public string Name { get; set; }

        public SimpleTask (string name) {
            Name = name;
        }
        public string GetName () {
             return Name;
        }
        public void Display (string indent) {
            Console.WriteLine ($"{indent} - {Name}");
        }
    }

    class CompositeTask : ITaskItem {
        public string Name {get; set; }
        private List<ITaskItem> list = new List<ITaskItem> ();

        public CompositeTask (string name) {
            Name = name;
        }
        public string GetName () {
            return Name;
        } 
        public void Add (ITaskItem item) {
            list.Add (item);
        }
        public void Display (string indent) {
            Console.WriteLine ($"{indent} --- {Name}");
           
            foreach ( var example in list) {
                example.Display(indent);
            }
        }
    }
    class Program {
        static void Main (string[] args) {
            var taskItem1 = new SimpleTask ("walking");
            var taskItem2 = new SimpleTask ("calling");
            var taskItem3 = new SimpleTask ("runing");

            var composite = new CompositeTask ("personal");
            composite.Add (taskItem1);
            composite.Add (taskItem2);
            composite.Add (taskItem3);

            var taskItem4 = new SimpleTask ("playing");
            var taskItem5 = new SimpleTask ("swimming");
            
            var composite1 = new CompositeTask ("secondary");
            composite1.Add (taskItem1);
            composite1.Add (taskItem2);

            var all = new CompositeTask ("All");
            all.Add (composite);
            all.Add (composite1);

            all.Display ("");
        }
    }

