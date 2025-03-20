import models.Dado;
import models.Moneda;
import models.Sorteo;

public class Main {
    public static void main(String[] args) {
        Dado dado = new Dado();
        dado.lanzar();

        Moneda moneda = new Moneda();
        moneda.lanzar();

        Sorteo dadoSorteo = new Dado();
        dadoSorteo.lanzar();

        Sorteo monedaSorto = new Moneda();
        monedaSorto.lanzar();
    }
}