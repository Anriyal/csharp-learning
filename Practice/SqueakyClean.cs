using System.Text;

public static class Identifier
{
    public static string Clean(string identifier)
    {
        StringBuilder result = new StringBuilder();
        bool upperNext = false;

        for (int i = 0; i < identifier.Length; i++)
        {
            char c = identifier[i];
            
            if (c == ' ')
            {
                result.Append('_');    
            }
            else if (char.IsControl(c))
            {
                result.Append("CTRL");    
            }
            else if (c == '-')
            {
                upperNext = true;
            }
            else if (upperNext)
            {
                result.Append(char.ToUpper(c));
                upperNext = false;
            }
            else if (!char.IsLetter(c))
            {
                
            }
            else if (c >= 'α' && c <= 'ω' )
            {
                
            }
            else
            {
                result.Append(c);
            }
        }

        return result.ToString();
    }
}
