using System;
using System.Text.RegularExpressions;

public static class Bob
{
    public static string Response(string statement)
    {
        //throw new NotImplementedException("You need to implement this function.");
        string response;
        statement = statement.Trim();
        if (String.IsNullOrWhiteSpace(statement))
        {
            response = "Fine. Be that way!";
        }
        else if (Regex.IsMatch(statement, "[A-Z]") && !Regex.IsMatch(statement, "[a-z]") 
                 && statement.EndsWith('?'))
        {
            response = "Calm down, I know what I'm doing!";
        }
        else if (Regex.IsMatch(statement, "[A-Z]") && !Regex.IsMatch(statement, "[a-z]"))
        {
            response = "Whoa, chill out!";
        }    
        else if (statement.EndsWith('?'))
        {
            response = "Sure.";
        }
        else
        {
            response = "Whatever.";
        }
        return response;
    }
}