package interfaces;

public interface VehiculoAereo {
    //es posible poner constantes estaticas pero no atributos
    static final String TIPO_COMBUSTIBLE = "diesel";

    //todoo por defecto es public y abstract

    //todos los metodos sin modificador
    void despegar();
    void aterrizar();
}
