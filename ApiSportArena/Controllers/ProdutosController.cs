using ApiSportArena.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ApiSportArena.Services;
using Microsoft.AspNetCore.Authorization;

namespace ApiSportArena.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController(ProdutoService produtoService) : ControllerBase
    {
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos()
        {
            return Ok(await produtoService.GetProdutos());
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Produto>> GetProdutoById(Guid id)
        {
            var produto = await produtoService.GetProdutoById(id);
            return produto is not null ? Ok(produto) : NotFound();
        }

        [Authorize(Roles = "Admin, Funcionário")]
        [HttpPost]
        public async Task<ActionResult<Produto>> PostProduto(Produto produto)
        {
            var produtoInserido = await produtoService.PostProduto(produto);

            return CreatedAtAction("GetProdutoById", new { id = produto.Id }, produtoInserido);
        }

        [Authorize(Roles = "Admin, Funcionário")]
        [HttpPut("{id}  ")]
        public async Task<ActionResult> PutProduto(Guid id, Produto produto)
        {
            var produtoAtualizado = await produtoService.PutProduto(id, produto);
            return produtoAtualizado is not null ? NoContent() : NotFound();
        }

        [HttpPut("{id}/estoque")]
        public async Task<IActionResult> MovimentarEstoque(Guid id, [FromBody] int quantidade)
        {
            try
            {
                var sucesso = await produtoService.MovimentarEstoque(id, quantidade);

                if (!sucesso)
                {
                    return Conflict("Estoque insuficiente");
                }

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProduto(Guid id)
        {
            var deletado = await produtoService.DeleteProduto(id);
            return deletado ? NoContent() : NotFound();
        }
    }
}
