import interfaces.PuedeCantar;
import models.Canario;
import models.Gallo;
import models.Persona;

public class Main {
    public static void main(String[] args) {
        Persona p = new Persona();
        p.cantar();

        Canario c = new Canario();
        c.cantar();

        Gallo g = new Gallo();
        g.cantar();

        PuedeCantar pPerson = new Persona();
        pPerson.cantar();
    }
}