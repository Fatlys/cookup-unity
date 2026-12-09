using UnityEngine;
using extOSC;

public class OscProcess : MonoBehaviour
{
    // Communication OSC
    public OSCReceiver oscReceiver;
    public OSCTransmitter oscTransmitter;

    // Valeurs à atteindre
    public int temperatureCible = 800;
    public int minuteurMin = 800;
    public int minuteurMax = 810;
    public int seuilPhoto = 900;

    // Valeurs des capteurs
    public int valeurPotentiometre = 0;
    public int valeurEncodeur = 0;
    public int valeurPhoto = 0;

    // Tests clavier
    public bool testClavier = true;

    // État des étapes
    bool etape1, etape2, etape3;

    // Images du four
    Texture2D four, vert1, vert2, vert3;


    void Start()
    {
        // Charger les images
        four = Resources.Load<Texture2D>("Four");
        vert1 = Resources.Load<Texture2D>("VoyantVert1");
        vert2 = Resources.Load<Texture2D>("VoyantVert2");
        vert3 = Resources.Load<Texture2D>("VoyantVert3");

        // Recevoir les messages OSC
        oscReceiver.Bind("/tourner", TraiterMessageTourner);
        oscReceiver.Bind("/enc/rot", TraiterMessageEncodeur);
        oscReceiver.Bind("/photo", TraiterMessagePhoto);
    }


    // ÉTAPE 1 : POTENTIOMÈTRE
    void TraiterMessageTourner(OSCMessage message)
    {
        // Récupérer la température
        valeurPotentiometre = message.Values[0].IntValue;

        // Valider la température
        if (valeurPotentiometre >= temperatureCible)
        {
            etape1 = true;
        }
    }


    // ÉTAPE 2 : ENCODEUR
    void TraiterMessageEncodeur(OSCMessage message)
    {
        // Récupérer la position
        valeurEncodeur = message.Values[0].IntValue;
    }


    // ÉTAPE 3 : PHOTORÉSISTANCE
    void TraiterMessagePhoto(OSCMessage message)
    {
        // Récupérer la luminosité
        valeurPhoto = message.Values[0].IntValue;
    }


    void Update()
    {
        // Tester sans Arduino
        if (testClavier)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                valeurPotentiometre = temperatureCible;
                etape1 = true;
            }

            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                valeurEncodeur = minuteurMin + 5;
            }

            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                valeurPhoto = seuilPhoto;
            }

            // Réinitialiser les étapes
            if (Input.GetKeyDown(KeyCode.R))
            {
                etape1 = false;
                etape2 = false;
                etape3 = false;

                valeurPotentiometre = 0;
                valeurEncodeur = 0;
                valeurPhoto = 0;
            }
        }


        // Vérifier le minuteur
        if (etape1 && valeurEncodeur >= minuteurMin
            && valeurEncodeur <= minuteurMax)
        {
            etape2 = true;
        }
        else
        {
            etape2 = false;
        }


        // Vérifier la cuisson
        if (etape2 && valeurPhoto >= seuilPhoto)
        {
            etape3 = true;
        }
        else
        {
            etape3 = false;
        }


        // Commander la DEL 1
        var oscMessage = new OSCMessage("/lumiere");
        oscMessage.AddValue(OSCValue.Int(etape1 ? 1 : 0));
        oscTransmitter.Send(oscMessage);


        // Commander la DEL 2
        var oscMessage2 = new OSCMessage("/lumiere2");
        oscMessage2.AddValue(OSCValue.Int(etape2 ? 1 : 0));
        oscTransmitter.Send(oscMessage2);


        // Commander la DEL 3
        var oscMessage3 = new OSCMessage("/lumiere3");
        oscMessage3.AddValue(OSCValue.Int(etape3 ? 1 : 0));
        oscTransmitter.Send(oscMessage3);
    }


    void OnGUI()
    {
        if (four == null) return;

        // Adapter le four à l'écran
        float s = Mathf.Min(Screen.width / 1448f,
                            Screen.height / 1086f);

        float x = (Screen.width - 1448 * s) / 2;
        float y = (Screen.height - 1086 * s) / 2;


        // Afficher le four
        GUI.DrawTexture(
            new Rect(x, y, 1448*s, 1086*s), four);


        // Afficher le voyant vert 1
        if (etape1)
        {
            GUI.DrawTexture(
                new Rect(x+542*s, y+720*s, 170*s, 170*s),
                vert1);
        }


        // Afficher le voyant vert 2
        if (etape2)
        {
            GUI.DrawTexture(
                new Rect(x+762*s, y+720*s, 170*s, 170*s),
                vert2);
        }


        // Afficher le voyant vert 3
        if (etape3)
        {
            GUI.DrawTexture(
                new Rect(x+983*s, y+720*s, 170*s, 170*s),
                vert3);
        }


        // Style des valeurs
        GUIStyle styleValeur = new GUIStyle(GUI.skin.label);

        styleValeur.alignment = TextAnchor.MiddleCenter;
        styleValeur.fontSize = Mathf.Max(12, (int)(28*s));
        styleValeur.fontStyle = FontStyle.Bold;
        styleValeur.normal.textColor = Color.white;


        // Afficher le potentiomètre
        GUI.Label(
            new Rect(x+517*s, y+665*s, 220*s, 65*s),
            "Température\n" + valeurPotentiometre + " / 1023",
            styleValeur);


        // Afficher l'encodeur
        GUI.Label(
            new Rect(x+737*s, y+665*s, 220*s, 65*s),
            "Minuteur\n" + valeurEncodeur + " / 1023",
            styleValeur);


        // Afficher la photorésistance
        GUI.Label(
            new Rect(x+958*s, y+665*s, 220*s, 65*s),
            "Cuisson\n" + valeurPhoto + " / 1023",
            styleValeur);


        // Afficher la victoire
        if (etape1 && etape2 && etape3)
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);

            style.alignment = TextAnchor.MiddleCenter;
            style.fontSize = Mathf.Max(12, (int)(58*s));
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = Color.green;

            GUI.Label(
                new Rect(x+320*s, y+320*s, 808*s, 300*s),
                "VICTOIRE !\nCuisson réussie", style);
        }
    }
}