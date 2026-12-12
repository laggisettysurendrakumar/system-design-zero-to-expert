import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
  scenarios: { local_gateway: { executor: 'constant-vus', vus: 2, duration: '4s', gracefulStop: '2s' } },
  maxRedirects: 0,
  thresholds: { http_reqs: ['count>=8'], http_req_failed: ['rate==0'], checks: ['rate==1'] },
};
export default function () {
  const response = http.get('http://gateway:8080/api/catalog/train', {
    headers: { Authorization: 'Bearer ' + __ENV.K6_TOKEN }, timeout: '2s',
  });
  check(response, { 'authorized catalog returned sample product':
      (r) => r.status === 200 && r.json('name') === 'Weekend train' });
  sleep(0.25);
}
