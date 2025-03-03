package models;

import java.util.Random;

public class Password {
    private String passwordValue;
    private int longitud;

    private static final int LONGITUD_DEFECTO = 8;

    private String generarPassword(){
        String passowrdGenerada = "";
        Random r = new Random();
        for(int i = 0; i < this.longitud; i++){
            //3 es exclusivo -> 0, 1, 2
            int tipoCaracter = r.nextInt(3);
            //0 -> num / 1 -> mayus / 2 -> minus
            if(tipoCaracter == 0){
                //num entre 0 y 9
                int numAl = r.nextInt(10);
                passowrdGenerada = passowrdGenerada + numAl;
            } else if (tipoCaracter == 1) {
                //caracter A y Z -> letra mayus
                //poner el (char) para pillar el correspondiente de la tabla ASCII
                char mayus = (char)r.nextInt(65, 91);
                passowrdGenerada = passowrdGenerada + mayus;
            }else {
                //caracer a y z -> letra min
                char minus = (char)r.nextInt(97, 123);
                passowrdGenerada = passowrdGenerada + minus;
            }
        }
        return passowrdGenerada;
    }

    public Password() {
        this.longitud = LONGITUD_DEFECTO;
        this.passwordValue = generarPassword();
    }

    public Password(int longitud) {
        this.longitud = longitud;
        this.passwordValue = generarPassword();
    }

    public boolean esFuerte(){
        int contadorNumeros = 0;
        int contadorMayus = 0;
        int contadorMinus = 0;

        char[] caracteres = this.passwordValue.toCharArray();

        for(int i = 0; i < caracteres.length; i++){
            if(Character.isDigit(caracteres[i])){
                contadorNumeros++;
            } else if (Character.isUpperCase(caracteres[i])) {
                contadorMayus++;
            }else {
                contadorMinus++;
            }
        }
        if(contadorMayus > 2 && contadorNumeros > 2 && contadorMinus > 1){
            return true;
        }else{
            return false;
        }
    }

    public boolean equal(Password p){
        if(this.passwordValue.equals(p.getPasswordValue())){
            return true;
        }else{
            return false;
        }
    }

    public String getPasswordValue() {
        return passwordValue;
    }

    public int getLongitud() {
        return longitud;
    }

    public void setLongitud(int longitud) {
        this.longitud = longitud;
    }
}
