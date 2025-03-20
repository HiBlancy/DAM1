package models;

public abstract class Sorteo {
    protected int posiblidades;

    public abstract void lanzar();

    public Sorteo() {
    }

    public Sorteo(int posiblidades) {
        this.posiblidades = posiblidades;
    }

    public int getPosiblidades() {
        return posiblidades;
    }

    public void setPosiblidades(int posiblidades) {
        this.posiblidades = posiblidades;
    }
}
