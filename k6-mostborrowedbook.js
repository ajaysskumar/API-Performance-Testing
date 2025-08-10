import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
  vus: 10, // number of virtual users
  duration: '10s', // test duration
};

export default function () {
  const res = http.get('http://localhost:5127/mostborrowedbook');
  check(res, {
    'status is 200': (r) => r.status === 200,
  });
  sleep(1);
}
