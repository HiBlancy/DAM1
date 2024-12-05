public class Pizza {
    private String tamanyo;
    private String tipo;
    private boolean estado;

    private final boolean PEDIDO = false;
    private final boolean SERVIDO = true;

    public Pizza(){
        this.estado = PEDIDO;
    }

    public Pizza(String tamanyo, String tipo){
        this.tamanyo = tamanyo;
        this.tipo = tipo;
        this.estado = PEDIDO;
    }

    public void sirve(){
        if(this.estado == SERVIDO){
            System.out.println("Esra pizza se ha servido");
        }else{
            this.estado = SERVIDO;
        }
    }

    public void imprimir(){
        if (estado == PEDIDO) {
            System.out.println("Pizza " + this.tipo + " " + this.tamanyo + ", esta pedida");
        }else{
            System.out.println("Pizza " + this.tipo + " " + this.tamanyo + ", esta servida");
        }
    }
}
