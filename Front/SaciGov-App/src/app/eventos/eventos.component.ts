import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-eventos',
  templateUrl: './eventos.component.html',
  styleUrls: ['./eventos.component.scss']
})
export class EventosComponent implements OnInit {

  // Para usar esta propriedade criada, dentro do nosso HTML <p>{{evento.Tema}}</p>
  // -- Isso irá mostrar a palavra Angular na index do projeto

  public eventos: any = []; // Alocamos um espaço de memória e demos um array ao eventos
  public eventosFiltrados: any = [];
  larguraImagem: number = 140;
  margemImagem: number = 2;
  exibirImagem: boolean = true; // Faz parte dos atributos do botão para mostrar imagens no laudo

  private _filtroLista: string = '';

  public get filtroLista(): string{
    return this._filtroLista;
  }

  /* Atribuimos value para a variável filtroLista */
  public set filtroLista(value: string) {
    this._filtroLista = value;
    this.eventosFiltrados = this.filtroLista ? this.filtrarEventos(this.filtroLista) : this.eventos;
  }
  /* Se temos valor no filtroLista, pegaremos e jogaremos dentro do filtrarEventos */

  filtrarEventos(filtrarPor:string) : any { /* Função pra filtrar todos os nossos eventos */
    filtrarPor = filtrarPor.toLowerCase();
    return this.eventos.filter(
    (evento: any) => evento.tema.toLocaleLowerCase().indexOf(filtrarPor) !== -1 ||
    evento.local.toLocaleLowerCase().indexOf(filtrarPor) !== -1
    )
  }

  constructor(private http: HttpClient) { }

  ngOnInit(): void { // Diretivas nos permitem manipular o HTML, método que vai ser chamado antes de inicializar a aplicação
    this.getEventos(); // Chamamos o getEventos e atribuimos para o this.eventos (abaixo) [Dentro dos colchetes]
  }

  alterarImagem() {
    this.exibirImagem =  !this.exibirImagem;
  }

  public getEventos(): void {
    this.http.get('https://localhost:7251/api/eventos').subscribe(
      response => {
        this.eventos = response;
        this.eventosFiltrados = this.eventos;
      },
      error => console.log(error)
    );
  }
}
