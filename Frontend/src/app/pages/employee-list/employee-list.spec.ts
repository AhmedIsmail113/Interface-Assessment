import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, Subject, throwError } from 'rxjs';
import { Employee, EmployeePage } from '../../models/employee';
import { EmployeeService } from '../../services/employee.service';
import { EmployeeList } from './employee-list';

const sara: Employee = {
  Id: '1',
  FullName: 'Sara Ali',
  Email: 'sara@example.com',
  JobTitle: 'Developer',
  Department: 'IT',
  HireDate: '2024-01-15',
  BaseMonthlySalary: 12000.5,
  Status: 'Active',
};

describe('EmployeeList', () => {
  const service = { getPage: vi.fn(), delete: vi.fn() };
  let fixture: ComponentFixture<EmployeeList>;
  let page: HTMLElement;

  beforeEach(() => {
    vi.resetAllMocks();
    service.getPage.mockReturnValue(of({ employees: [sara], hasNextPage: true }));
    service.delete.mockReturnValue(of(null));
    TestBed.configureTestingModule({
      providers: [provideRouter([]), { provide: EmployeeService, useValue: service }],
    });
  });

  afterEach(() => vi.useRealTimers());

  async function createPage(): Promise<void> {
    fixture = TestBed.createComponent(EmployeeList);
    page = fixture.nativeElement;
    await fixture.whenStable();
  }

  function button(text: string): HTMLButtonElement {
    return [...page.querySelectorAll('button')].find((item) => item.textContent?.trim() === text)!;
  }

  async function click(text: string): Promise<void> {
    button(text).click();
    await fixture.whenStable();
  }

  it('shows the employees', async () => {
    await createPage();

    const row = page.querySelector('tbody tr')!.textContent;
    expect(row).toContain('Sara Ali');
    expect(row).toContain('15 Jan 2024');
    expect(row).toContain('12,000.50');
  });

  it('shows a message when nothing is found', async () => {
    service.getPage.mockReturnValue(of({ employees: [], hasNextPage: false }));
    await createPage();

    expect(page.textContent).toContain('No employees found.');
  });

  it('shows an error when the list cannot be loaded, and still works afterwards', async () => {
    service.getPage.mockReturnValueOnce(throwError(() => new Error()));
    await createPage();
    expect(page.querySelector('[role=alert]')?.textContent).toContain('Something went wrong');

    fixture.componentInstance['goToPage'](1);
    await fixture.whenStable();
    expect(page.querySelector('[role=alert]')).toBeNull();
    expect(page.textContent).toContain('Sara Ali');
  });

  it('moves between pages', async () => {
    await createPage();
    expect(button('Previous').disabled).toBe(true);

    service.getPage.mockReturnValue(of({ employees: [sara], hasNextPage: false }));
    await click('Next');

    expect(service.getPage.mock.lastCall![0]).toBe(2);
    expect(page.textContent).toContain('Page 2');
    expect(button('Next').disabled).toBe(true);
  });

  it('searches once after typing stops, from the first page', async () => {
    await createPage();
    await click('Next');
    service.getPage.mockClear();
    vi.useFakeTimers();

    const input = page.querySelector<HTMLInputElement>('#name')!;
    for (const value of ['s', 'sa']) {
      input.value = value;
      input.dispatchEvent(new Event('input'));
    }
    vi.advanceTimersByTime(300);

    expect(service.getPage.mock.calls).toEqual([[1, { name: 'sa', department: '', status: '' }]]);
  });

  it('ignores a late answer to an older request', async () => {
    const older = new Subject<EmployeePage>();
    service.getPage.mockReturnValueOnce(older);
    await createPage();

    fixture.componentInstance['goToPage'](1);
    older.next({ employees: [{ ...sara, FullName: 'Old Result' }], hasNextPage: false });
    await fixture.whenStable();

    expect(page.textContent).toContain('Sara Ali');
    expect(page.textContent).not.toContain('Old Result');
  });

  it('deletes only after confirmation', async () => {
    const confirm = vi.spyOn(window, 'confirm').mockReturnValue(false);
    await createPage();
    await click('Delete');
    expect(service.delete).not.toHaveBeenCalled();

    confirm.mockReturnValue(true);
    await click('Delete');
    expect(confirm).toHaveBeenCalledWith('Delete Sara Ali?');
    expect(service.delete).toHaveBeenCalledWith('1');
    expect(service.getPage).toHaveBeenCalledTimes(2);
  });

  it('goes back a page after deleting its only employee', async () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);
    await createPage();
    await click('Next');
    await click('Delete');

    expect(service.getPage.mock.lastCall![0]).toBe(1);
  });
});
