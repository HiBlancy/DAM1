import formas.formas1dimension.Curva;
import formas.formas1dimension.Recta;
import formas.formas2dimensiones.Cuadrilatero;
import formas.formas2dimensiones.Elipse;
import formas.formas2dimensiones.Triangulo;
import formas.formas3dimensiones.Cilindro;
import formas.formas3dimensiones.Cono;
import formas.formas3dimensiones.Esfera;

public class Main {
    public static void main(String[] args) {

        Curva curva = new Curva();
        curva.Soy();
        Recta recta = new Recta();
        recta.Soy();

        Cuadrilatero cuadrilatero = new Cuadrilatero();
        cuadrilatero.Soy();
        Elipse elipse = new Elipse();
        elipse.Soy();
        Triangulo triangulo = new Triangulo();
        triangulo.Soy();

        Cilindro cilindro = new Cilindro();
        cilindro.Soy();
        Cono cono = new Cono();
        cono.Soy();
        Esfera esfera = new Esfera();
        esfera.Soy();

    }
}