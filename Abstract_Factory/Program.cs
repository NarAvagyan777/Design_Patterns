//Task 2:
//You are building a GUI library that supports two styles: LightTheme and DarkTheme.
//Each theme must provide its own version of Button, TextBox, and CheckBox.

using System;

interface ITextbox {
    void Write();
}

interface IButton {
    void Write();
}

interface ICheckbox {
    void Write();
}

interface IGuiLibrary {
    IButton CreateButton();
    ITextbox CreateTextbox();
    ICheckbox CreateCheckbox();
}

class LightThemeButton : IButton {
    public void Write() {
        Console.WriteLine("LightTheme Button");
    }
}

class LightThemeTextBox : ITextbox {
    public void Write() {
        Console.WriteLine("LightTheme Textbox");
    }
}

class LightThemeCheckBox : ICheckbox {
    public void Write() {
        Console.WriteLine("LightTheme CheckBox");
    }
}

class LightThemeGuiLibrary : IGuiLibrary {
    public IButton CreateButton() => new LightThemeButton();
    public ITextbox CreateTextbox() => new LightThemeTextBox();
    public ICheckbox CreateCheckbox() => new LightThemeCheckBox();
}

class DarkThemeButton : IButton {
    public void Write() {
        Console.WriteLine("Dark Button");
    }
}

class DarkThemeCheckBox : ICheckbox {
    public void Write() {
        Console.WriteLine("Dark CheckBox");
    }
}

class DarkThemeTextBox : ITextbox {
    public void Write() {
        Console.WriteLine("Dark TextBox");
    }
}

class DarkThemeGuiLibrary : IGuiLibrary {
    public IButton CreateButton() => new DarkThemeButton();
    public ITextbox CreateTextbox() => new DarkThemeTextBox();
    public ICheckbox CreateCheckbox() => new DarkThemeCheckBox();
}

class Use {
    private IButton _button;
    private ICheckbox _checkbox;
    private ITextbox _textbox;

    public Use(IGuiLibrary guiLibrary) {
        _button = guiLibrary.CreateButton();
        _checkbox = guiLibrary.CreateCheckbox();
        _textbox = guiLibrary.CreateTextbox();   
    }

    public void Write2() {
        _button.Write();
        _checkbox.Write();
        _textbox.Write();
    }
}

class Program {
    static void Main(string[] args) {
        Console.WriteLine("Choose Lighth or Dark: ");
        string str = Console.ReadLine().ToLower();

        IGuiLibrary guiLibrary;

        if (str == "light") {
            guiLibrary = new LightThemeGuiLibrary();
        }
        else if (str == "dark") {
            guiLibrary = new DarkThemeGuiLibrary();
        }
        else {
            throw new Exception("Invalid input. Please choose 'light' or 'dark'.");
        }

        Use use = new Use(guiLibrary);
        use.Write2();
    }
}

