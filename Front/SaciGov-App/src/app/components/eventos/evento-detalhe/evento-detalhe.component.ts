import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

import { NgxSpinnerService } from 'ngx-spinner';
import { BsLocaleService } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';

import { EventoService } from '@app/services/evento.service';
import { Evento } from '@app/models/Evento';
import { CompileTemplateMetadata } from '@angular/compiler';
import { idLocale } from 'ngx-bootstrap/chronos';

@Component({
  selector: 'app-evento-detalhe',
  templateUrl: './evento-detalhe.component.html',
  styleUrls: ['./evento-detalhe.component.scss'],
})

export class EventoDetalheComponent implements OnInit {

  evento = {} as Evento;
  form!: FormGroup;
  estadoSalvar = 'post';

  // Toda vez que chamar o f, chama um dos form controls
  get f(): any {
    return this.form.controls;
  }

  get bsConfig() : any {

    return  {  dateInputFormat: 'DD/MM/YYYY',
    adaptivePosition: true,
    isAnimated: true,
    containerClass: 'theme-default',
    showWeekNumbers: false
  };
}

constructor(private fb: FormBuilder,
  private localeService: BsLocaleService,
  private router: ActivatedRoute,
  private eventoService: EventoService,
  private spinner: NgxSpinnerService,
  private toastr: ToastrService)
  {
    this.localeService.use('pt-br'); // Deixa o calendário dentro +NOVO em PT-BR
  }

  public carregarEvento(): void {
    const eventoIdParam = this.router.snapshot.paramMap.get('id');

    if(eventoIdParam != null){
      this.spinner.show();

      this.estadoSalvar = 'put';

      this.eventoService.getEventoById(+eventoIdParam).subscribe(
        (evento: Evento) => {
          this.evento = {...evento};
          this.form.patchValue(this.evento);
        },
        (error: any) => {
          this.spinner.hide(),
          this.toastr.error('Erro ao carregar evento.', 'Erro!');
          console.error(error);
        },
        () => this.spinner.hide(),
        );
      }
    }

    ngOnInit(): void {
      this.carregarEvento();
      this.validation();
    }

    // Adicionar novos campos para os laudos (eventos) campo +NOVO
    // Validators tornam o preenchimento dos campos obrigatórios
    // minLength quantidade miníma de letras, max máxima

    public validation(): void {
      this.form = this.fb.group({
        tema: ['',[Validators.required, Validators.minLength(4), Validators.maxLength(50)]],
        local: ['', Validators.required],
        dataEvento: ['', Validators.required],
        qtdPessoas: ['', [Validators.required, Validators.max(120000)]],
        telefone: ['', Validators.required],
        email: ['', [Validators.required, Validators.email]],
        imagemURL: ['', Validators.required],
      });
    }

    public resetForm(): void {
      this.form.reset();
    }

    public cssValidator(campoForm: FormControl): any {
      return {'is-invalid': campoForm.errors && campoForm.touched}
    }

    public salvarAlteracao(): void {
      this.spinner.show();
      if (this.form.valid) {

        this.evento = (this.estadoSalvar === 'post')
                  ? {...this.form.value} // ...usado pois o form são todos os campos do formulário
                  : {id: this.evento.id, ...this.form.value};

          this.eventoService[this.estadoSalvar](this.evento).subscribe (
          () => this.toastr.success('Evento salvo com sucesso!', 'Sucesso'),
          (error: any) => {
            console.error(error);
            this.spinner.hide();
            this.toastr.error('Error ao salvar evento', 'Erro')
          },
          () => this.spinner.hide()
          );
        }
      }
    }
