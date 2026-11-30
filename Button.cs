using System;

public class Button
{
    public string Title { get; set; }
    public Delegate? Action { get; set; }

    public Button(string title, Delegate? action)
    {
        Title = title;
        Action = action;
    }

    public void Click(params object[] args)
    {
        Console.Write("Кнопка \"" + Title + "\": ");
        if (Action == null)
        {
            Console.WriteLine("дію не задано");
            return;
        }

        object? result = Action.DynamicInvoke(args);
        if (result != null)
        {
            Console.WriteLine("результат = " + result);
        }
    }
}
