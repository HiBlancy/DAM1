package models;

public class Agenda {
    private Contacto[] contactos;

    private final int LONGITUD_DEFECTO = 10;

    public Agenda(){
        this.contactos = new Contacto[LONGITUD_DEFECTO];
    }
    public Agenda(int longitud){
        this.contactos = new Contacto[longitud];
    }

    public boolean exiteContacto(Contacto c){
        boolean existe = false;
        //bucle for each que intera sobre cada uno de los elementos del array de contactos
        for(Contacto contacto: this.contactos){
            //por cada contacto comporbamos si no esta a null y su es igual al contacto pasado por parametro
            //null -> si se trata de acceder a un metodo/propiedad ed un objeto a null el programa explota.
            if(contacto != null && contacto.getNombre().equals(c.getNombre())){
                existe = true;
                break;
            }
        }
        return existe;
    }

    public boolean agendaLlena(){
        //comprobamos la ultima poscion del array y si esta null lo comprueba
        //si no esya mill, es que hay algo en la ultima poscion y esta llena
        if(this.contactos[this.contactos.length - 1] == null){
            return false;
        }else{
            return true;
        }
    }

    public void agregarContacto(Contacto c){
        //se comprueba si la agenda esta llena o el contacto ya existe
        if(agendaLlena()){
            System.out.printf("La agenda esta llena");
        }else if(exiteContacto(c)){
            System.out.printf("El contacto ya existe");
        }else{
            //si hay hueco se introduce el nuevo contexto en la primera posicion libre
            for(int i = 0; i < this.contactos.length; i++){
                if(this.contactos[i] == null){
                    this.contactos[i] = c;
                    break;
                }
            }
        }
    }

    public void listarContactos(){
        for(Contacto c: this.contactos){
            if (c != null){
                System.out.println(c);
            }
        }
    }

    public void buscarContacto(String nombre){
        for(Contacto c: this.contactos){
            if(c != null && c.getNombre().equals(nombre)){
                System.out.printf("Telf: " + c.getTelefono());
            }
        }
    }

    private int buscarPosicion(Contacto c){
        int posicion = -1;

        for(int i = 0; i < this.contactos.length; i++){
            if(this.contactos[i] != null && this.contactos[i].getNombre().equals(c.getNombre())){
                posicion = i;
                break;
            }
        }
        return posicion;
    }

    public void eliminarContacto(Contacto c){
        int pos = buscarPosicion(c);
        if(pos == -1){
            System.out.printf("No existe tal contacto");
        }else {
            for(int i = 0; i < this.contactos.length - 1; i++){
                this.contactos[i] = this.contactos[i + 1];
                this.contactos[i + 1] = null;
            }
        }
    }

    public int huecosLibres(){
        int contadorHuecos = 0;

        for(Contacto c: this.contactos){
            if(c == null){
                contadorHuecos++;
            }
        }
        return contadorHuecos;
    }
}
