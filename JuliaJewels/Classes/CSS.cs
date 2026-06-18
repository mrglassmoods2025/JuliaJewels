using System.Web.UI;
using System.Web.UI.WebControls;

namespace JuliaJewels.Classes
{
    public class CssAdder
    {
        public void AddCss(Page page, string brand)
        {
            string path = ""; // Default CSS file

            switch (brand)
            {
                case "RAW":
                    path = "../Raw.css";
                    break;
                case "Smackdown":
                    path = "../Smackdown.css";
                    break;
                case "NXT":
                    path = "../NXT.css";
                    break;
                default:
                    path = "../Other.css";
                    break;
            }

            Literal cssFile = new Literal() { Text = @"<link href=""" + page.ResolveUrl(path) + @""" type=""text/css"" rel=""stylesheet"" />" };
            page.Header.Controls.Add(cssFile);
        }
    }
}