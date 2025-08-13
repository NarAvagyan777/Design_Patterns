using System;

public interface IDocument {
    string GetDocument();
}
public class PlainTextDocument : IDocument {
    private string _text;

    public PlainTextDocument (string text) {
        _text = text;
    }
    public string GetDocument () {
        return _text;
    }
}
public abstract class DocumentDecorator : IDocument {
    protected IDocument document;

    public DocumentDecorator (IDocument document) {
        this.document = document;
    }
    public abstract string GetDocument ();
}

public class Bold : DocumentDecorator {
    public Bold (IDocument document) : base (document) {}

    public override string GetDocument() {
        return $"Bold {document.GetDocument()} Bold";
    }    
}

public class Italic : DocumentDecorator {
    public Italic (IDocument document) : base (document) {}

    public override string GetDocument() {
        return $"Italic {document.GetDocument()} Italic";
    }    
}

public class UnderLine : DocumentDecorator {
    public UnderLine (IDocument document) : base (document) {}

    public override string GetDocument() {
        return $"UnderLine  {document.GetDocument()} UnderLine";
    }    
}
 public class Program {
    static void Main (string[] args) {
        IDocument document = new PlainTextDocument("Hello");
        document = new Bold (document);
        document = new UnderLine (document);
        document = new Italic (document);
        Console.WriteLine (document.GetDocument());
    }
 }