import bn from './bn.json';
import en from './en.json';

type Tree = { [key: string]: string | Tree };

function flatten(tree: Tree, prefix = ''): Record<string, string> {
  return Object.entries(tree).reduce<Record<string, string>>((out, [k, v]) => {
    const key = prefix ? `${prefix}.${k}` : k;
    return typeof v === 'string' ? { ...out, [key]: v } : { ...out, ...flatten(v, key) };
  }, {});
}

const placeholders = (s: string) => (s.match(/\{\{\s*\w+\s*\}\}/g) ?? []).map((p) => p.replace(/\s/g, '')).sort();

describe('locales', () => {
  const b = flatten(bn as Tree);
  // English may split a key into i18next plural forms (key_one / key_other); Bangla has one form.
  const e = Object.entries(flatten(en as Tree)).reduce<Record<string, string>>((out, [k, v]) => {
    const base = k.replace(/_(one|other)$/, '');
    return { ...out, [base]: out[base] ?? v };
  }, {});

  it('have the same keys in Bangla and English', () => {
    expect(Object.keys(e).sort()).toEqual(Object.keys(b).sort());
  });

  it('use the same placeholders in both languages', () => {
    for (const key of Object.keys(b)) expect([key, placeholders(e[key] ?? '')]).toEqual([key, placeholders(b[key])]);
  });

  it('keep English text free of Bangla script, except the language name', () => {
    const bangla = Object.entries(e).filter(([k, v]) => k !== 'language.bn' && /[ঀ-৿]/.test(v));
    expect(bangla).toEqual([]);
  });
});
