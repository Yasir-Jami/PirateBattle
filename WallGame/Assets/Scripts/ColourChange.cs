using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColourChange : MonoBehaviour
{
    [Header("Materials")]
    public Material Default; // Assign default material for NPC if no colour selected
    public Material Blue;    
    public Material Red;     

    public Material Green; 

    public Material Orange;
    
    public Material Yellow;

    public Material Purple;

    public Material Magenta;


    private Dictionary<string, Material> colourMaterials;

    [Header("Parts to Change Colour")]
    public List<Renderer> ShipParts; // Drag all the renderers from the ship hierarchy into this list in the inspector for the part that change colour
    
    [Header("Select Ship Colour")]

    /* IMPORTANT for Mitch
    Right now the colour is being selected via a Dropdown in the insecptor
    we will remove this and create a function where we get the player input from Addplayer
    and use that to ge the SelectedColour and put that into the SetColour function
    */
    public ShipColour SelectedColour = ShipColour.Default; // Have it set to default originally
    public enum ShipColour
    {
        Default,
        Blue,
        Red,
        Orange,
        Green,
        Yellow,
        Purple,
        Magenta
    }
    void Start()
    {
        //Sets up the dictionary
        //Debug.Log("Dictionary at Start: " + colourMaterials);
        if (colourMaterials == null)
        {
            Initialize();
            SetColour(SelectedColour.ToString());
        }
    }

    // Function to set the material colour
    public void SetColour(string colourName)
    {
        // If no material is found, set to default ERROR handling
        //Debug.Log(colourMaterials);
        //Debug.Log(colourName);
        if (colourMaterials == null)
        {
            string temp = colourName;
            //Debug.Log("Temp: " + temp);
            Initialize();
            //Debug.Log("Has Colour: " + colourMaterials.ContainsKey(temp));
            SetColour(temp);
        }
        else if (!colourMaterials.ContainsKey(colourName)) 
        {
            //Debug.LogWarning($"Colour '{colourName}' not found. Using default.");
            colourName = "Default";
        }

        Material selectedMaterial = colourMaterials[colourName];

        foreach (Renderer part in ShipParts)
        {
            if (part != null)
            {
                part.material = selectedMaterial;
            }
        }
    }

    public void AlterColor(Color shipColor)
    {
        if (shipColor.r == 255 && shipColor.g == 0 && shipColor.b == 0)
        {
            SetColour("Red");
        }

        if (shipColor.r == 0 && shipColor.g == 255 && shipColor.b == 0)
        {
            SetColour("Green");
        }

        if (shipColor.r == 0 && shipColor.g == 0 && shipColor.b == 255)
        {
            SetColour("Blue");
        }

        if (shipColor.r == 255 && shipColor.g == 255 && shipColor.b == 0)
        {
            SetColour("Yellow");
        }

        if (shipColor.r == 255 && shipColor.g == 105 && shipColor.b == 0)
        {
            SetColour("Orange");
        }

        if (shipColor.r == 160 && shipColor.g == 32 && shipColor.b == 240)
        {
            SetColour("Purple");
        }

        if (shipColor.r == 253 && shipColor.g == 61 && shipColor.b == 181)
        {
            SetColour("Magenta");
        }
    }

    private void Initialize()
    {
        // Initialize materials dictionary
        colourMaterials = new Dictionary<string, Material>
        {
            { "Default", Default },
            { "Blue", Blue },
            { "Red", Red },
            { "Orange", Orange},
            { "Green", Green },
            { "Yellow", Yellow},
            { "Purple", Purple},
            { "Magenta", Magenta}
        };
    }
}
