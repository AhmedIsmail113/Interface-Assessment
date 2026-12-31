import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { createTokens } from '../../testing/tokens';
import { Login } from './login';

describe('Login', () => {
  let fixture: ComponentFixture<Login>;
  let page: HTMLElement;
  let api: HttpTestingController;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    fixture = TestBed.createComponent(Login);
    page = fixture.nativeElement;
    api = TestBed.inject(HttpTestingController);
    await fixture.whenStable();
  });

  afterEach(() => {
    api.verify();
    sessionStorage.clear();
  });

  async function submit(email: string, password: string): Promise<void> {
    for (const [id, value] of [
      ['email', email],
      ['password', password],
    ]) {
      const input = page.querySelector<HTMLInputElement>(`#${id}`)!;
      input.value = value;
      input.dispatchEvent(new Event('input'));
    }
    page.querySelector<HTMLButtonElement>('button')!.click();
    await fixture.whenStable();
  }

  it('shows field errors and does not call the API', async () => {
    await submit('', '');
    expect(page.textContent).toContain('Email is required.');
    expect(page.textContent).toContain('Password is required.');

    await submit('not-an-email', 'secret');
    expect(page.textContent).toContain('Email is not in a valid format.');
  });

  it('opens the home page after login', async () => {
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
    await submit('hr@example.com', 'secret');

    const login = api.expectOne('/api/auth/login');
    expect(login.request.body).toEqual({ Email: 'hr@example.com', Password: 'secret' });
    login.flush(createTokens('HR'));

    expect(navigate).toHaveBeenCalledWith('/employees');
  });

  it('shows the message from the API when login fails', async () => {
    await submit('hr@example.com', 'wrong');
    api
      .expectOne('/api/auth/login')
      .flush({ detail: 'Wrong email or password.' }, { status: 401, statusText: 'Unauthorized' });
    await fixture.whenStable();

    expect(page.querySelector('[role=alert]')?.textContent).toBe('Wrong email or password.');
    expect(page.querySelector<HTMLButtonElement>('button')!.disabled).toBe(false);
  });
});
