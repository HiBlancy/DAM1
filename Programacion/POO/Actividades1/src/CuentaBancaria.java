public class CuentaBancaria {
    private String iban;
    private String titular;
    private double saldo;

    public CuentaBancaria(String iban, String titular){
        this.iban = iban;
        this.titular = titular;
        this.saldo = 0;
    }
    public String getIban(){
        return this.iban;
    }
    public void setIban(String iban){
        this.iban = iban;
    }

    public String getTitular(){
        return this.titular;
    }

    public double getSaldo(){
        return this.saldo;
    }

    public void ingreso(double cantidad){
        if(cantidad <= 0){
            System.out.println("ERROR: la cantidad a ingresar tiene que ser superior a 0");
        }else{
            this.saldo += cantidad;
            if(cantidad >= 3000){
                System.out.println("AVISO: Se notificara a haciendo");
            }
        }
    }

    public void retirada(double cantidad){
        if (cantidad <= 0) {
            System.out.println("ERROR: la cantidad a retirar tiene que ser superior a 0");
        }else{
            if((this.saldo - saldo) < -50){
                System.out.println("ERROR: No puedes hacer la retirada");
            }else{
                this.saldo -= cantidad;
                if(this.saldo < 0){
                    System.out.println("AVISO: Estas en negativo");
                }
                if(cantidad >= 3000){
                    System.out.println("AVISO: Se notificara a haciendo");
                }
            }
        }
    }
    public void mostrarDatos(){
        System.out.println("-----DATOS CUENTA------");
        System.out.println("IBAN: " + this.iban);
        System.out.println("TITULAR: " + this.titular);
        System.out.println("SALDO: " + this.saldo);

    }
}
