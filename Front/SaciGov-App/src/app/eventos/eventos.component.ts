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

  public eventos: any;

  constructor(private http: HttpClient) { }

  ngOnInit(): void { // Diretivas nos permitem manipular o HTML, método que vai ser chamado antes de inicializar a aplicação
    this.getEventos(); // Chamamos o getEventos e atribuimos para o this.eventos (abaixo) [Dentro dos colchetes]
  }


  public getEventos(): void {
    this.http.get('https://localhost:7251/api/eventos').subscribe(
      response => this.eventos = response,
      error => console.log(error)
    );
  }
}
