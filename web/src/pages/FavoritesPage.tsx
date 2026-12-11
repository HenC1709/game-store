import {useState} from 'react'
import type {Product} from '../types/product'
import ProductCard from '../components/ProductCard'
import EmptyState from '../components/EmptyState'
import '../components/ProductGrid.css'
import './FavoritesPage.css'
const sampleFavorites: Product[] =[
    {id:1,name: 'Elden Ring', platform:'PS5',price:59.99,imageUrl:'https://placehold.co/300x400?text=Elden+Ring',inStock:true},
    {id:4,name: 'Hades',platform:'PC',price:24.99,imageUrl:'https://placehold.co/300x400?text=Hades', inStock: true},
    {id:5,name: 'Stardew Valley',platform:'PC',price:14.99,imageUrl:'https://placehold.co/300x400?text=Stardew', inStock: true},
]
export default function FavoritesPage(){
    const[favorites,setFavorites]=useState<Product[]>(sampleFavorites)

    function removeFavorites(id:number){
        setFavorites(favorites.filter((game) =>game.id !== id))
    }
    
    if(favorites.length===0){
    return<EmptyState text="aun no tienes juegos favoritos" icon=":("/>
    }
       return(
           <section className="favorites-page">
            <h1 className="favorites-page_title">favoritos ({favorites.length})</h1>
            <div className="product-grid">
                {favorites.map((game) =>(
                    <div className="favorites-page_item" key={game.id}>
                        <ProductCard product={game}/>
                        <button
                            className="favorites-page_remove"
                            onClick={() => removeFavotites(game.id)}
                        >
                            Quitar
                        </button>
                    </div>
                ))}
            </div>
        </section>

    )

}
