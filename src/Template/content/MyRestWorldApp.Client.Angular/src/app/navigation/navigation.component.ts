import { Component } from '@angular/core';
import { MenuItem } from 'primeng/api';
import { MenubarModule } from 'primeng/menubar';
import { AppMenu } from '../app.routes';

@Component({
  selector: 'app-navigation',
  templateUrl: './navigation.component.html',
  imports: [MenubarModule]
})
export class NavigationComponent {
  public readonly menu: MenuItem[] = AppMenu;
}
