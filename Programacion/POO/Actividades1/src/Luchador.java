class Equipo {
    // Atributos
    private static int contadorPosiciones = 1; // Para asignar posiciones automáticamente
    private String nombre;
    private int posicion;
    private boolean esProfesorado;
    private String goleador;
    private String capitan;

    // Constructor
    public Equipo(String nombre, boolean esProfesorado, String goleador, String capitan) {
        this.nombre = nombre;
        this.posicion = contadorPosiciones++;
        this.esProfesorado = esProfesorado;
        this.goleador = goleador;
        this.capitan = capitan;
    }

    // Getters y Setters
    public String getNombre() {
        return nombre;
    }

    public void setNombre(String nombre) {
        this.nombre = nombre;
    }

    public int getPosicion() {
        return posicion;
    }

    public void setPosicion(int posicion) {
        this.posicion = posicion;
    }

    public boolean isEsProfesorado() {
        return esProfesorado;
    }

    public void setEsProfesorado(boolean esProfesorado) {
        this.esProfesorado = esProfesorado;
    }

    public String getGoleador() {
        return goleador;
    }

    public void setGoleador(String goleador) {
        this.goleador = goleador;
    }

    public String getCapitan() {
        return capitan;
    }

    public void setCapitan(String capitan) {
        this.capitan = capitan;
    }

    // Métodos funcionales
    public boolean esPodio() {
        return this.posicion <= 3;
    }

    public void ganarContra(Equipo otro) {
        if (Math.abs(this.posicion - otro.posicion) == 1) { // Solo pueden enfrentarse si están en posiciones consecutivas
            System.out.println(this.nombre + " ha ganado contra " + otro.nombre);
            intercambiarPosiciones(otro);
        } else {
            System.out.println("¡Los equipos no están en posiciones consecutivas y no pueden enfrentarse!");
        }
    }

    public void perderContra(Equipo otro) {
        if (Math.abs(this.posicion - otro.posicion) == 1) { // Solo pueden enfrentarse si están en posiciones consecutivas
            System.out.println(this.nombre + " ha perdido contra " + otro.nombre);
            intercambiarPosiciones(otro);
        } else {
            System.out.println("¡Los equipos no están en posiciones consecutivas y no pueden enfrentarse!");
        }
    }

    public void nuevoGoleador(String nuevoGoleador) {
        this.goleador = nuevoGoleador;
        System.out.println("Encara " + nuevoGoleador + ". Encara " + nuevoGoleador + ". Encara " + nuevoGoleador + ".");
        System.out.println("Gol. Gol. Gol.");
    }

    public int verPosicion() {
        if (esPodio()) {
            System.out.println("PODIO");
        }
        return this.posicion;
    }

    private void intercambiarPosiciones(Equipo otro) {
        int temp = this.posicion;
        this.posicion = otro.posicion;
        otro.posicion = temp;
    }

    public void mostrarInfo() {
        System.out.printf("Nombre: %s, Posición: %d, Profesorado: %b, Goleador: %s, Capitán: %s%n",
                nombre, posicion, esProfesorado, goleador, capitan);
    }
}
