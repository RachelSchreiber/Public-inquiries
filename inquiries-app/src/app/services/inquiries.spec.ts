import { TestBed } from '@angular/core/testing';

import { Inquiries } from './inquiries';

describe('Inquiries', () => {
  let service: Inquiries;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(Inquiries);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
