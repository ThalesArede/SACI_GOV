import { Router } from '@angular/router';
import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-nav',
  templateUrl: './nav.component.html',
  styleUrls: ['./nav.component.scss']
})
export class NavComponent implements OnInit {
  isCollapsed = true;
  constructor(private router: Router) { }

  ngOnInit(): void { }

  // Usado para ocultar o menu da aplicação na tela de login
  showMenu(): boolean {
    return this.router.url != '/user/login';
  }
}
