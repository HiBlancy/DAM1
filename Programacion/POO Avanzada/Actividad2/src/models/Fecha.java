package models;

public class Fecha {
    private int dia;
    private int mes;
    private int anio;

    public Fecha() {
    }

    public Fecha(int dia, int anio, int mes) {
        this.dia = dia;
        this.anio = anio;
        this.mes = mes;
    }

    public int getDia() {
        return dia;
    }

    public void setDia(int dia) {
        this.dia = dia;
    }

    public int getAnio() {
        return anio;
    }

    public void setAnio(int anio) {
        this.anio = anio;
    }

    public int getMes() {
        return mes;
    }

    public void setMes(int mes) {
        this.mes = mes;
    }

    public boolean fechaCorrecta(){
        if(dia >= 1 && dia <= 31 && mes >= 1 && mes <= 12 && anio > 0){
            return true;
        }else{
            return false;
        }
    }

    public void diaSiguiente(){
        this.dia++;

        if(!fechaCorrecta()){
            this.dia = 1;
            this.mes++;
        }
        if (!fechaCorrecta()){
            this.mes = 1;
            this.anio++;
        }
    }
}
