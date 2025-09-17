using System.Xml.Linq;
using Raylib_cs;

namespace ScoundrelCS.src
{
    public class AtlasLoader
    {
        //Here we get will make the dictionary of the spritesheet by using the XML file that came with it.
        public static Dictionary<string, Rectangle> LoadCardAtlas(string xmlPath)
        {
            var atlas = new Dictionary<string, Rectangle>();
            //Loading the xml
            XDocument doc = XDocument.Load(xmlPath);

            //In the XML we have a element called <TextureAtlas> and all cards are a <SubTexture>
            //We will interate over every <SubTexture>
            foreach (var subTexture in doc.Root.Elements("SubTexture"))
            {
                //Get the atributes and place on variables
                string name = subTexture.Attribute("name").Value;
                int x = int.Parse(subTexture.Attribute("x").Value);
                int y = int.Parse(subTexture.Attribute("y").Value);
                int width = int.Parse(subTexture.Attribute("width").Value);
                int height = int.Parse(subTexture.Attribute("height").Value);

                //Convert a filename (ex: "cardHeartsQ.png") to a key (ex: "H_Q")
                string key = ConvertNameToKey(name);

                //If the key is valid goes on the dictionary
                if (key != null)
                {
                    atlas[key] = new Rectangle(x, y, width, height);
                }
            }

            return atlas;
        }

        //Auxiliary function to parse the filename to a valid Key!
        private static string ConvertNameToKey(string fileName)
        {
            //Remove the "card" and ".png" from the file name
            string clearName = fileName.Replace("card", "").Replace(".png", "");


            //We Separate the suit from the value (ex: "HeartsQ" -> "Hearts" and "Q")
            string suitStr = "";
            string valueStr = "";

            if (clearName.StartsWith("Clubs")) { suitStr = "C"; valueStr = clearName.Replace("Clubs", ""); }
            else if (clearName.StartsWith("Diamonds")) { suitStr = "D"; valueStr = clearName.Replace("Diamonds", ""); }
            else if (clearName.StartsWith("Hearts")) { suitStr = "H"; valueStr = clearName.Replace("Hearts", ""); }
            else if (clearName.StartsWith("Spades")) { suitStr = "S"; valueStr = clearName.Replace("Spades", ""); }
            else
            {
                return null;
            }

            return $"{suitStr}_{valueStr}";
        }
    }
}