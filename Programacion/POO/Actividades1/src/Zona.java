public class Zona {
    private int entradasDisponibles;

    public Zona(int entradasDisponibles){
        this.entradasDisponibles = entradasDisponibles;
    }

    public int getEntradasDisponibles() {
        return this.entradasDisponibles;
    }
    public void vender(int numEntradas) {
        if (this.entradasDisponibles == 0) {
            System.out.println("Lo siento, las entradas para esa zona están agotadas.");
        } else if (this.entradasDisponibles < numEntradas) {
            System.out.println("Sólo  me  quedan  " +
                    this.entradasDisponibles + " entradas para esa zona.");
        } else if (this.entradasDisponibles >= numEntradas) {
            entradasDisponibles -= numEntradas;
            System.out.println("Aquí tiene sus " + numEntradas + " entradas, gracias.");
        }
    }
}
