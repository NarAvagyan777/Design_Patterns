//Task 1:
//Create a ConfigurationManager class that stores application settings like theme, language, and version
//It should always return the same instance wherever used.

using System;


class Single {
    private static Single _instance;

    public string Theme { get; set; }
    public string Language { get; set; }
    public string Version { get; set; }

    private   Single () {
        Theme = "Dark";
        Language = "English";
        Version = "2.0";
    }
    public static Single Instance () {
        if (_instance == null) {
            _instance = new Single ();
        }
        return _instance;
    }
    public void Display () {
        Console.WriteLine ($"Them: {Theme}\nLanguage: {Language}\nVersion: {Version}");
    }
}
class Program {
    static void Main (string [] args) {
        Single single = Single.Instance ();
        single.Display ();
    }
}