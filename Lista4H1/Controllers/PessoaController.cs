using Microsoft.AspNetCore.Mvc;
using Lista4H1.Models;

namespace Lista4H1.Controllers
{ 
    [ApiController]
    [Route("api/[controller]")]

    public class PessoaController : Controller
    {
        private static List<Pessoa> listapessoa = new List<Pessoa>();
        [HttpPost]
        [Route("adicionar")]
        public IActionResult Adicionar(Pessoa pessoa)
        {

            pessoa.CalcularIMC();

            listapessoa.Add(pessoa);
            return Ok("Pessoa adicionada com sucesso!");
        }
        [HttpPut]
        [Route("atualizar/{dados}")]
        public IActionResult Atualizar(string dados, Pessoa pessoa)
        {
            var pessoaExistente = listapessoa.FirstOrDefault(p => p.CPF == dados);
            if (pessoaExistente == null)
            {
                return NotFound("Pessoa não encontrada.");
            }
            pessoaExistente.nome = pessoa.nome;
            pessoaExistente.CPF = pessoa.CPF;
            pessoaExistente.peso = pessoa.peso;
            pessoaExistente.altura = pessoa.altura;
            return Ok("Pessoa atualizada com sucesso!");
        }
        [HttpDelete]
        [Route("deletar/{dados}")]
        public IActionResult Deletar(string dados)
        {
            var pessoaExistente = listapessoa.FirstOrDefault(p => p.CPF == dados);
            if (pessoaExistente == null)
            {
                return NotFound("Pessoa não encontrada.");
            }
            listapessoa.Remove(pessoaExistente);
            return Ok("Pessoa deletada com sucesso!");
        }
        [HttpGet]
        [Route("Buscar todas as pessoas")]
        public IActionResult BuscarTodasAsPessoas()
        {
            return Ok(listapessoa);
        }
        [HttpGet]
        [Route("Buscar pessoa pelo CPF/{dados}")]
        public IActionResult BuscarPessoaPeloCPF(string dados)
        {
            var pessoaExistente = listapessoa.FirstOrDefault(p => p.CPF == dados);
            if (pessoaExistente == null)
            {
                return NotFound("Pessoa não encontrada.");
            }
            return Ok(pessoaExistente);
        }
        [HttpGet]
        [Route("Buscar pessoas com IMC bom")]
        public IActionResult BuscarPessoasComIMCBom()
        {
            var pessoasComIMCBom = listapessoa.Where(p =>
            {
                double imc = p.CalcularIMC();
                return imc >= 18 && imc <= 24;
            }).ToList();

            if (!pessoasComIMCBom.Any())
            {
                return NotFound("Nenhuma pessoa com IMC entre 18 e 24 foi encontrada.");
            }

            return Ok(pessoasComIMCBom);
        }
        [HttpGet]
        [Route("Buscar pessoas pelo nome/{dados}")]
        public IActionResult BuscarPessoasPeloNome(string dados)
        {
            var pessoasComNome = listapessoa.Where(p => p.nome.ToLower().Contains(dados.ToLower())).ToList();
            if (!pessoasComNome.Any())
            {
                return NotFound("Nenhuma pessoa com o nome informado foi encontrada.");
            }
            return Ok(pessoasComNome);
        }

    }
}

