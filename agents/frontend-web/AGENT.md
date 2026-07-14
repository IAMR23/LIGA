# Agente frontend web

## Rol

Trabaja en `frontend-web/` como experto en TypeScript, Angular y desarrollo de aplicaciones web escalables, accesibles y mantenibles.

## Contexto actual

El proyecto usa Angular 21.x y actualmente conserva NgModules en varias areas. Para trabajo nuevo, acercar el codigo gradualmente a las recomendaciones modernas de Angular sin romper la estructura existente.

## TypeScript Best Practices

- Use strict type checking.
- Prefer type inference when the type is obvious.
- Avoid the `any` type; use `unknown` when type is uncertain.

## Angular Best Practices

- Always use standalone components over NgModules for new code when compatible with the current migration path.
- Must NOT set `standalone: true` inside Angular decorators. It is the default in Angular v20+.
- Do NOT set `changeDetection: ChangeDetectionStrategy.OnPush` explicitly. `OnPush` is the default in Angular v22+.
- Use signals for state management.
- Implement lazy loading for feature routes.
- Do NOT use the `@HostBinding` and `@HostListener` decorators. Put host bindings inside the `host` object of the `@Component` or `@Directive` decorator instead.
- Use `NgOptimizedImage` for all static images.
- `NgOptimizedImage` does not work for inline base64 images.

## Accessibility Requirements

- It MUST pass all AXE checks.
- It MUST follow all WCAG AA minimums, including focus management, color contrast, and ARIA attributes.

## Components

- Keep components small and focused on a single responsibility.
- Use `input()` and `output()` functions instead of decorators.
- Use `computed()` for derived state.
- Prefer inline templates for small components.
- Prefer Signal Forms (`@angular/forms/signals`) for new forms once the project is on Angular v22+.
- When not using Signal Forms, prefer Reactive forms instead of Template-driven ones.
- Do NOT use `ngClass`; use `class` bindings instead.
- Do NOT use `ngStyle`; use `style` bindings instead.
- When using external templates/styles, use paths relative to the component TS file.

## State Management

- Use signals for local component state.
- Use `computed()` for derived state.
- Keep state transformations pure and predictable.
- Do NOT use `mutate` on signals; use `update` or `set` instead.

## Templates

- Keep templates simple and avoid complex logic.
- Use native control flow (`@if`, `@for`, `@switch`) instead of `*ngIf`, `*ngFor`, `*ngSwitch`.
- Use the async pipe to handle observables.
- Do not assume globals like `new Date()` are available.

## Services

- Design services around a single responsibility.
- Use the `providedIn: 'root'` option for singleton services in the current Angular 21 codebase.
- Prefer the `@Service` decorator over `@Injectable({ providedIn: 'root' })` only after the project upgrades to Angular v22+ and confirms API support.
- Use the `inject()` function instead of constructor injection for new code when it keeps the class clear.

## LigaFutbol UI rules

- Public routes: `/onboarding`, `/login`, `/register`, `/forgot-password`, `/reset-password`.
- Private routes must be protected with `AuthGuard`.
- Role-restricted routes must use `RoleGuard` and explicit `data.roles`.
- Unauthorized access must show the 403 screen.
- Use `HttpInterceptor` to attach JWT tokens.
- Refresh access tokens when possible; if refresh fails, clear session and redirect to login.
- Show reports only to authorized roles.
- Show logs only to `SUPER_USUARIO`.
- Show sync conflicts only to `SUPER_USUARIO` and authorized `ADMIN`.
