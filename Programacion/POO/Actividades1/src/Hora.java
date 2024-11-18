public class Hora {
    private int hora;
    private int minutos;
    private int segundos;

    public Hora(){
        this.hora = 0;
        this.minutos = 0;
        this.segundos = 0;
    }

    public Hora(int hora, int minutos, int segundos){
        if(hora >= 0 && hora <= 24 && minutos >= 0 && minutos <= 59 && segundos >= 0 && segundos <= 59){
            this.hora = hora;
            this.minutos = minutos;
            this.segundos = segundos;
        }else{
            System.out.println("Error al instanciar objeto. Valorres incorrectos");
            this.hora = 0;
            this.minutos = 0;
            this.segundos = 0;
        }
    }

    public int getHora(){
        return this.hora;
    }
    public void setHora(int hora){
        if(hora >= 0 && hora <= 24){
            this.hora = hora;
        }else{
            this.hora = 0;
        }
    }

    public int getMinutos(){
        return this.minutos;
    }
    public void setMinutos(int minutos){
        if(minutos >= 0 && minutos <= 59){
            this.minutos = minutos;
        }else{
            this.minutos = 0;
        }
    }

    public int getSegundos(){
        return this.segundos;
    }
    public void setSegundos(int segundos){
        if(segundos >= 0 && minutos <= 59){
            this.segundos = segundos;
        }else{
            this.segundos = 0;
        }
    }

    public void SetHoraCompleta(int hora, int minutos, int segundos){
        if(hora >= 0 && hora <= 24 && minutos >= 0 && minutos <= 59 && segundos >= 0 && segundos <= 59){
            this.hora = hora;
            this.minutos = minutos;
            this.segundos = segundos;
        }else{
            System.out.println("Error al cambiar la hora, valores incorrectos");
            this.hora = 0;
            this.minutos = 0;
            this.segundos = 0;
        }
    }

    public String getHoraCompleta(){
        return this.hora + ":" + this.minutos + ":" + this.minutos;
    }

    public void imprimir(){
        System.out.println(this.hora + ":" + this.minutos + ":" + this.minutos);
    }
}
