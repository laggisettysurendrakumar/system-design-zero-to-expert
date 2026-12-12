import http from 'k6/http';
import { check, sleep } from 'k6';

const mode = __ENV.COURSE_PROFILE;
if (mode !== 'baseline' && mode !== 'fault') throw new Error('Expected baseline or fault');
const path = mode === 'fault' ? '/quote/fault' : '/quote';

export const options = {
  scenarios: {
    small_local_run: {
      executor: 'constant-vus',
      vus: 2,
      duration: '5s',
      gracefulStop: '2s',
    },
  },
  thresholds: {
    http_reqs: ['count>=10'],
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<1000'],
    checks: ['rate==1'],
  },
  maxRedirects: 0,
};

let observedFault = false;
export default function () {
  const result = http.get('http://quote-api:8080' + path, { timeout: '1s' });
  if (mode === 'fault' && !observedFault && result.status === 503 &&
      result.json('title') === 'Synthetic failure') {
    console.log('COURSE_OBSERVED_SYNTHETIC_503');
    observedFault = true;
  }
  check(result, {
    'quote is HTTP 200': (r) => r.status === 200,
    'quote is INR 750': (r) => r.status === 200 && r.json('price') === 750 &&
      r.json('currency') === 'INR',
  });
  sleep(0.2);
}
