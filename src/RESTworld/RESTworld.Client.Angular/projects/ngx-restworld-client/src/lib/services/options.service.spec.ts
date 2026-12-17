import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Options, Property } from '@wertzui/ngx-hal-client';

import { OptionsService } from './options.service';
import { ProblemService } from './problem.service';
import { RestWorldClientCollection } from './restworld-client-collection';

describe('OptionsService', () => {
  it('sends ordering before the server-side limit and reloads when ordering changes', async () => {
    const getListByUri = vi.fn().mockResolvedValue({ body: { _embedded: { items: [] } } });
    TestBed.configureTestingModule({
      providers: [
        OptionsService,
        { provide: RestWorldClientCollection, useValue: { getClient: () => ({ getListByUri }) } },
        { provide: ProblemService, useValue: { checkResponseDisplayErrorsAndThrow: vi.fn() } }
      ]
    });
    const property = Object.assign(new Property({ name: 'test', value: '' }), {
      options: new Options({ promptField: 'name', link: { href: '/options{?$filter,$orderby,$top}' } })
    });
    const manager = TestBed.runInInjectionContext(() => TestBed.inject(OptionsService).getManager(
      signal('test'), signal(property), signal(undefined), signal(undefined), signal(undefined)
    ));

    TestBed.tick();
    expect(getListByUri).not.toHaveBeenCalled();

    await manager.updateItemsFromFilter("contains(name, 'a')", "(name eq 'a') desc, name asc");
    TestBed.tick();
    await vi.waitFor(() => expect(getListByUri).toHaveBeenCalledTimes(1));
    expect(getListByUri).toHaveBeenLastCalledWith('/options{?$filter,$orderby,$top}', {
      $filter: "contains(name, 'a')", $orderby: "(name eq 'a') desc, name asc", $top: 10
    }, expect.anything());

    await manager.updateItemsFromFilter("contains(name, 'a')", 'name asc');
    TestBed.tick();
    await vi.waitFor(() => expect(getListByUri).toHaveBeenCalledTimes(2));
    expect(getListByUri).toHaveBeenLastCalledWith('/options{?$filter,$orderby,$top}', {
      $filter: "contains(name, 'a')", $orderby: 'name asc', $top: 10
    }, expect.anything());

    await manager.updateItemsFromFilter("contains(name, 'a')");
    TestBed.tick();
    await vi.waitFor(() => expect(getListByUri).toHaveBeenCalledTimes(3));
    expect(getListByUri).toHaveBeenLastCalledWith('/options{?$filter,$orderby,$top}', {
      $filter: "contains(name, 'a')", $orderby: 'name', $top: 10
    }, expect.anything());

    await manager.updateItemsFromSearch('a', true);
    TestBed.tick();
    await vi.waitFor(() => expect(getListByUri).toHaveBeenCalledTimes(4));
    await manager.updateItemsFromFilter("contains(name, 'a')");
    TestBed.tick();
    await vi.waitFor(() => expect(getListByUri).toHaveBeenCalledTimes(5));
    expect(getListByUri).toHaveBeenLastCalledWith('/options{?$filter,$orderby,$top}', {
      $filter: "contains(name, 'a')", $orderby: 'name', $top: 10
    }, expect.anything());
  });

  it.each([
    {
      search: '12', caseSensitive: false, promptField: 'name', valueField: 'id',
      filter: "(id eq 12)  or (contains(toupper(name), '12'))",
      orderBy: "((id eq 12) or (toupper(name) eq '12')) desc, name asc"
    },
    {
      search: "O'Brien", caseSensitive: true, promptField: undefined, valueField: 'id',
      filter: "contains(prompt, 'O''Brien')",
      orderBy: "(prompt eq 'O''Brien') desc, prompt asc"
    },
    {
      search: '12cats', caseSensitive: false, promptField: 'name', valueField: 'id',
      filter: "contains(toupper(name), '12CATS')",
      orderBy: "(toupper(name) eq '12CATS') desc, name asc"
    }
  ])('builds a matching filter and exact-match order for $search', async ({ search, caseSensitive, promptField, valueField, filter, orderBy }) => {
    const getListByUri = vi.fn().mockResolvedValue({ body: { _embedded: { items: [] } } });
    TestBed.configureTestingModule({
      providers: [
        OptionsService,
        { provide: RestWorldClientCollection, useValue: { getClient: () => ({ getListByUri }) } },
        { provide: ProblemService, useValue: { checkResponseDisplayErrorsAndThrow: vi.fn() } }
      ]
    });
    const property = Object.assign(new Property({ name: 'test', value: '' }), {
      options: new Options({ promptField, valueField, link: { href: '/options{?$filter,$orderby,$top}' } })
    });
    const manager = TestBed.runInInjectionContext(() => TestBed.inject(OptionsService).getManager(
      signal('test'), signal(property), signal(undefined), signal(undefined), signal(undefined)
    ));

    TestBed.tick();
    await manager.updateItemsFromSearch(search, caseSensitive);
    TestBed.tick();
    await vi.waitFor(() => expect(getListByUri).toHaveBeenCalledTimes(1));
    expect(getListByUri).toHaveBeenCalledWith('/options{?$filter,$orderby,$top}', {
      $filter: filter, $orderby: orderBy, $top: 10
    }, expect.anything());
  });
});
