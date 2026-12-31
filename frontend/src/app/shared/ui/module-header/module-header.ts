import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-module-header',
  imports: [MatButtonModule, MatIconModule],
  templateUrl: './module-header.html',
  styleUrl: './module-header.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ModuleHeader {
  readonly title = input.required<string>();
  readonly actionLabel = input<string | null>(null);
  readonly actionIcon = input('add');

  readonly action = output<void>();
}