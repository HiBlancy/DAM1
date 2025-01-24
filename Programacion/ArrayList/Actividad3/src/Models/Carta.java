package Models;

public class Carta {
    public int numero;
    public String palo;
    public String nombre;

    //Cartca c = new Carta();
    //No crea el objeto con datos, pero los genero todos de manera aleatoria
    public Carta() {
        this.numero = generarNumero();
        this.palo = generarPalo();
        this.nombre = generarNombre();
    }

    //Creamos objeto pasandole datos, no generamos nada de manera aleatoria
    public Carta(int numero, String palo) {
        this.numero = numero;
        this.palo = palo;
        this.nombre = generarNombre();
    }

    public int getNumero() {
        return numero;
    }

    public void setNumero(int numero) {
        this.numero = numero;
    }

    public String getNombre() {
        return nombre;
    }

    public void setNombre(String nombre) {
        this.nombre = nombre;
    }

    public String getPalo() {
        return palo;
    }

    public void setPalo(String palo) {
        this.palo = palo;
    }

    @Override
    public String toString() {
        return "Carta{" +
                "numero=" + numero +
                ", palo='" + palo + '\'' +
                ", nombre='" + nombre + '\'' +
                '}';
    }

    private int generarNumero(){
        //num de la baraja -> 1 - 12

        return (int)(Math.random() * 12) + 1;
    }

    private String generarPalo(){
        // espadas, oros, bastos y copas

        String[] palo = {"espadas", "oros", "bastos", "copas"};
        int pos = (int)(Math.random() * palo.length);

        return palo[pos];
    }

    private String generarNombre(){
        if (this.numero == 10){
            return "Sota de " + this.palo;
        }
        if (this.numero == 11){
            return "Caballo de " + this.palo;
        }
        if (this.numero == 12){
            return "Rey de " + this.palo;
        }

        return this.numero + " de " + this.palo;
    }
}
