import { Component, OnInit, TemplateRef } from '@angular/core';
import { Router } from '@angular/router';
import { BsModalRef, BsModalService } from 'ngx-bootstrap/modal';
import { NgxSpinnerService } from 'ngx-spinner';
import { ToastrService } from 'ngx-toastr';
import { Evento } from '@app/models/Evento';
import { EventoService } from '@app/services/evento.service';
import { environment } from '@environments/environment';

@Component({
  selector: 'app-evento-lista',
  templateUrl: './evento-lista.component.html',
  styleUrls: ['./evento-lista.component.scss']
})
export class EventoListaComponent implements OnInit {

  // Para usar esta propriedade criada, dentro do nosso HTML <p>{{evento.Tema}}</p>
  // -- Isso irá mostrar a palavra Angular na index do projeto

  modalRef?: BsModalRef;
  public eventos: Evento[] = []; // Alocamos um espaço de memória e demos um array ao eventos
  public eventosFiltrados: Evento[] = [];
  public eventoId = 0;

  public larguraImagem = 90;
  public margemImagem = 2;
  public exibirImagem = true; // Faz parte dos atributos do botão para mostrar imagens no laudo
  private filtroListado = '';

  public get filtroLista(): string{
    return this.filtroListado;
  }

  /* Atribuimos value para a variável filtroLista */
  public set filtroLista(value: string) {
    this.filtroListado = value;
    this.eventosFiltrados = this.filtroLista ? this.filtrarEventos(this.filtroLista) : this.eventos;
  }
  /* Se temos valor no filtroLista, pegaremos e jogaremos dentro do filtrarEventos */

  public filtrarEventos(filtrarPor:string): Evento[] { /* Função pra filtrar todos os nossos eventos */
  filtrarPor = filtrarPor.toLowerCase();
  return this.eventos.filter(
    (evento: any) => evento.tema.toLocaleLowerCase().indexOf(filtrarPor) !== -1 ||
    evento.local.toLocaleLowerCase().indexOf(filtrarPor) !== -1
    );
  }

  constructor(
    private eventoService: EventoService,
    private modalService: BsModalService,
    private toastr: ToastrService,
    private spinner: NgxSpinnerService,
    private router: Router
    ) { }

    public ngOnInit(): void { // Diretivas nos permitem manipular o HTML, método que vai ser chamado antes de inicializar a aplicação
      this.spinner.show();
      this.carregarEventos();
    }

    // Chamamos o getEventos e atribuimos para o this.eventos (abaixo) [Dentro dos colchetes]
    public alterarImagem(): void {
      this.exibirImagem =  !this.exibirImagem;
    }

    public mostraImagem(imagemURL: string): string {
      return (imagemURL !== '')
      ? `${environment.apiURL}resources/images/${imagemURL}`
      : 'assets/img/semImagem.jpg'
    }


    public carregarEventos(): void {
      this.eventoService.getEventos().subscribe({
        next: (eventos: Evento[]) => {
          this.eventos = eventos;
          this.eventosFiltrados = this.eventos;
        },
        error: (error: any) => {
          this.spinner.hide();
          this.toastr.error('Erro ao Carregar os Eventos', 'Erro!');
        },
        complete: () => this.spinner.hide()
      });
    }
    // openModal chamado quando cliclamos em excluir eventos
    openModal(event: any, template: TemplateRef<any>, eventoId: number): void {
      event.stopPropagation();
      this.eventoId = eventoId;
      this.modalRef = this.modalService.show(template, {class: 'modal-sm'});
    }
    // Escolhemos o que aparece na caixa de confirm, delete/ N delete
    confirm(): void {
      this.modalRef?.hide();
      this.spinner.show();

      this.eventoService.deleteEvento(this.eventoId).subscribe(
        (result: any) => {
          if (result.message === 'Deletado') {
            this.toastr.success('Laudo deletado com sucesso', 'Deletado!');
            this.carregarEventos();
          }
        },
        (error: any) => {
          console.error(error);
          this.toastr.error(`Erro ao tentar deletar o evento ${this.eventoId}`, 'Erro');
        },
        ).add(() => this.spinner.hide());
      }

      decline(): void {
        this.modalRef?.hide();
        this.toastr.success('Laudo não deletado', 'Salvo!');
      }

      detalheEvento(id: number): void {
        this.router.navigate([`eventos/detalhe/${id}`]);
      }
    }
